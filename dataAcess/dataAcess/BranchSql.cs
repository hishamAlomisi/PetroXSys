using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace dataAcess
{
    internal static class BranchSql
    {
        [DataContract]
        private sealed class Selections
        {
            [DataMember(Name = "addBranchId")]
            public TableSelection[] Tables { get; set; }

            [DataMember(Name = "modifyViews")]
            public ViewSelection[] Views { get; set; }

            [DataMember(Name = "allowManagementInsert")]
            public string[] ManagementWrites { get; set; }
        }

        [DataContract]
        private sealed class TableSelection
        {
            [DataMember(Name = "table")]
            public string Name { get; set; }

            [DataMember(Name = "existingRowsBranchId")]
            public long OriginalBranchId { get; set; }
        }

        [DataContract]
        private sealed class ViewSelection
        {
            [DataMember(Name = "view")]
            public string Name { get; set; }

            [DataMember(Name = "branchSourceTable")]
            public string Source { get; set; }
        }

        private sealed class Source
        {
            internal Source(string name, bool operation, bool managementWrite, bool view = false)
            {
                Name = name;
                Operation = operation;
                ManagementWrite = managementWrite;
                View = view;
            }

            internal string Name { get; }
            internal bool Operation { get; }
            internal bool ManagementWrite { get; }
            internal bool View { get; }
            internal bool IsAccounts => Name.Equals("dbo.tblAccounts", StringComparison.OrdinalIgnoreCase);
        }

        private static readonly Lazy<Dictionary<string, Source>> Sources = new Lazy<Dictionary<string, Source>>(LoadSources);

        private static readonly Dictionary<string, string> AggregateViews = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["dbo.viewExchangeDeff"] = "dbo.PetroXSelected_viewExchangeDeff",
            ["dbo.ViewDeffrent"] = "dbo.PetroXSelected_ViewDeffrent",
            ["dbo.viewTrialBalanc"] = "dbo.PetroXSelected_viewTrialBalanc"
        };

        private static Dictionary<string, Source> LoadSources()
        {
            using Stream stream = typeof(BranchSql).Assembly.GetManifestResourceStream("PetroX.BranchSchema.json");
            var manifest = (Selections)new DataContractJsonSerializer(typeof(Selections)).ReadObject(stream);
            var writable = new HashSet<string>(manifest.ManagementWrites, StringComparer.OrdinalIgnoreCase);
            // These tables catalog entities used in accounting or station postings.
            var reference = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "dbo.tblEmployees", "dbo.tblPumps", "dbo.tblStation_Tanks", "dbo.tblWorkers",
                "dbo.tblWorkersMaterials", "petrox_api.MessageDevices"
            };
            var sources = new Dictionary<string, Source>(StringComparer.OrdinalIgnoreCase);
            foreach (TableSelection table in manifest.Tables)
            {
                bool operation = (table.OriginalBranchId != clsSettings.AdministrationBranchID
                    && !reference.Contains(table.Name))
                    || table.Name == "petrox_api.PayrollPostings" || table.Name == "dbo.tblDocumentsFunds";
                sources.Add(table.Name, new Source(table.Name, operation, writable.Contains(table.Name)));
            }
            sources.Add("dbo.tblMultiReceiptHeaders", new Source("dbo.tblMultiReceiptHeaders", true, false));
            foreach (ViewSelection view in manifest.Views)
                sources.Add(view.Name, new Source(view.Name, sources[view.Source].Operation, false, view: true));
            return sources;
        }

        internal static string Read(string sql, long branch, BranchDataScope.Selection selection, bool filterReferenceSources)
        {
            if (branch == clsSettings.AdministrationBranchID && selection == null)
                return Write(sql, branch);
            return Rewrite(sql, branch, selection, true, filterReferenceSources);
        }

        internal static string Write(string sql, long branch) => Rewrite(sql, branch, null, false, false);

        private static string Rewrite(string sql, long branch, BranchDataScope.Selection selection, bool read, bool filterReferenceSources)
        {
            if (string.IsNullOrWhiteSpace(sql)) return sql;
            var parser = new TSql100Parser(initialQuotedIdentifiers: true);
            using var input = new StringReader(sql);
            TSqlFragment parsed = parser.Parse(input, out IList<ParseError> errors);
            if (errors.Count != 0)
            {
                bool mentionsScopedSource = parser.GetTokenStream(new StringReader(sql), out _)
                    .Any(token => token.TokenType != TSqlTokenType.AsciiStringLiteral &&
                        token.TokenType != TSqlTokenType.UnicodeStringLiteral &&
                        Sources.Value.ContainsKey("dbo." + token.Text?.Trim('[', ']', '"')));
                if (!mentionsScopedSource) return sql;
                throw new InvalidOperationException("تعذّر تحديد نطاق الفروع للاستعلام. " + errors[0].Message);
            }

            var rewrite = new QueryRewrite(sql, branch, selection);
            parsed.Accept(new Writes(rewrite));
            if (read) parsed.Accept(new Reads(rewrite, filterReferenceSources));
            return rewrite.Result();
        }

        private static string Quote(string identifier) => "[" + identifier.Replace("]", "]]") + "]";

        private static Source Find(NamedTableReference table)
        {
            SchemaObjectName name = table?.SchemaObject;
            if (name == null) return null;
            string key = (name.SchemaIdentifier?.Value ?? "dbo") + "." + name.BaseIdentifier.Value;
            Sources.Value.TryGetValue(key, out Source source);
            return source;
        }

        private static IEnumerable<NamedTableReference> NamedTables(TableReference table)
        {
            if (table is NamedTableReference named) yield return named;
            else if (table is JoinTableReference join)
            {
                foreach (var child in NamedTables(join.FirstTableReference)) yield return child;
                foreach (var child in NamedTables(join.SecondTableReference)) yield return child;
            }
            else if (table is JoinParenthesisTableReference parenthesis)
            {
                foreach (var child in NamedTables(parenthesis.Join)) yield return child;
            }
        }

        private static IEnumerable<NamedTableReference> NamedTables(FromClause from) =>
            from?.TableReferences.SelectMany(NamedTables) ?? Enumerable.Empty<NamedTableReference>();

        private sealed class QueryRewrite
        {
            private readonly string sql;
            private readonly List<(int Start, int Length, string Replacement)> edits =
                new List<(int Start, int Length, string Replacement)>();

            internal QueryRewrite(string sql, long branchID, BranchDataScope.Selection selection)
            {
                this.sql = sql;
                BranchID = branchID;
                Selection = selection;
            }

            internal long BranchID { get; }
            internal bool Administration => BranchID == clsSettings.AdministrationBranchID;
            internal BranchDataScope.Selection Selection { get; }

            internal string Text(TSqlFragment fragment) => sql.Substring(fragment.StartOffset, fragment.FragmentLength);

            internal void Edit(int start, int length, string replacement) => edits.Add((start, length, replacement));

            internal void Where(TSqlFragment query, WhereClause where, string condition)
            {
                if (where == null)
                {
                    Edit(query.StartOffset + query.FragmentLength, 0, " WHERE " + condition);
                    return;
                }
                // Add around the old expression so any edits to nested subqueries stay intact.
                BooleanExpression expression = where.SearchCondition;
                Edit(expression.StartOffset, 0, "(");
                Edit(expression.StartOffset + expression.FragmentLength, 0, ") AND " + condition);
            }

            internal string StandardPredicate(string column) =>
                column + " IN (1," + BranchDatabase.SqlNumber(BranchID) + ")";

            internal string WritePredicate(string column) =>
                column + " = " + BranchDatabase.SqlNumber(BranchID);

            internal string Result()
            {
                var builder = new StringBuilder(sql);
                foreach (var edit in edits.OrderByDescending(item => item.Start).ThenByDescending(item => item.Length))
                {
                    builder.Remove(edit.Start, edit.Length);
                    builder.Insert(edit.Start, edit.Replacement);
                }
                return builder.ToString();
            }
        }

        private sealed class Reads : TSqlFragmentVisitor
        {
            private readonly QueryRewrite rewrite;
            private readonly bool filterReferenceSources;
            private readonly HashSet<QuerySpecification> topLevel = new HashSet<QuerySpecification>();
            private int operationAncestors;

            internal Reads(QueryRewrite rewrite, bool filterReferenceSources)
            {
                this.rewrite = rewrite;
                this.filterReferenceSources = filterReferenceSources;
            }

            public override void ExplicitVisit(SelectStatement node)
            {
                if (node.QueryExpression is QuerySpecification query && node.Into == null) topLevel.Add(query);
                base.ExplicitVisit(node);
            }

            public override void ExplicitVisit(InsertStatement node) { }
            public override void ExplicitVisit(UpdateStatement node) { }
            public override void ExplicitVisit(DeleteStatement node) { }
            public override void ExplicitVisit(MergeStatement node) { }
            public override void ExplicitVisit(CreateProcedureStatement node) { }
            public override void ExplicitVisit(AlterProcedureStatement node) { }
            public override void ExplicitVisit(CreateViewStatement node) { }
            public override void ExplicitVisit(AlterViewStatement node) { }

            public override void ExplicitVisit(QuerySpecification query)
            {
                var named = NamedTables(query.FromClause).ToArray();
                var operation = named.FirstOrDefault(table => Find(table)?.Operation == true);
                var sourceScan = new OperationSources();
                query.FromClause?.Accept(sourceScan);
                bool operationQuery = operation != null || sourceScan.Found;
                NamedTableReference target = operation;
                if (target == null && filterReferenceSources && operationAncestors == 0)
                    target = FirstNamed(query.FromClause?.TableReferences.FirstOrDefault());
                Source source = Find(target);
                if (source != null) ScopeSource(query, target, source);

                if (operationQuery) operationAncestors++;
                base.ExplicitVisit(query);
                if (operationQuery) operationAncestors--;
            }

            private static NamedTableReference FirstNamed(TableReference table)
            {
                if (table is NamedTableReference named) return named;
                if (table is JoinTableReference join) return FirstNamed(join.FirstTableReference);
                if (table is JoinParenthesisTableReference parenthesis) return FirstNamed(parenthesis.Join);
                return null;
            }

            private sealed class OperationSources : TSqlFragmentVisitor
            {
                internal bool Found { get; private set; }

                public override void Visit(NamedTableReference node)
                {
                    if (Find(node)?.Operation == true) Found = true;
                }
            }

            private void ScopeSource(QuerySpecification query, NamedTableReference table, Source source)
            {
                bool eligible = source.Operation || rewrite.Selection?.IncludeReferenceRecords == true;
                bool branchesSelected = eligible && rewrite.Selection?.Branches.Length > 0;
                string sqlSource = null;
                if (AggregateViews.TryGetValue(source.Name, out string function))
                {
                    if (rewrite.Administration && branchesSelected)
                    {
                        if (!BranchDatabase.HasAggregateSelection)
                            throw new InvalidOperationException("حدّث قاعدة البيانات لتصفية هذا التقرير حسب الفروع.");
                        string branches = string.Concat(rewrite.Selection.Branches.Select(id =>
                            "<branch>" + BranchDatabase.SqlNumber(id) + "</branch>"));
                        sqlSource = function + "(CONVERT(xml,N'<branches>" + branches + "</branches>'))";
                    }
                }
                else
                {
                    string condition = null;
                    if (!rewrite.Administration)
                    {
                        condition = rewrite.StandardPredicate("BranchID");
                        if (source.IsAccounts)
                        {
                            condition += @" OR EXISTS(SELECT 1 FROM dbo.tblAccountsGroups sx
WHERE LTRIM(RTRIM(sx.AccountsGroupName))=N'حسابات مشتركة بين الفروع'
  AND CHARINDEX(','+CONVERT(varchar(20),[branchSource].[ID])+',',','+
      REPLACE(COALESCE(CONVERT(varchar(max),sx.AccountsList),''),' ','')+',')>0)";
                        }
                    }
                    else if (branchesSelected)
                    {
                        condition = "EXISTS (SELECT 1 FROM #PetroXSelectedBranches selectedBranch" +
                            " WHERE selectedBranch.BranchID = [branchSource].[BranchID])";
                    }
                    if (condition != null)
                    {
                        string hints = table.TableHints.Count == 0 ? "" :
                            " WITH (" + string.Join(", ", table.TableHints.Select(rewrite.Text)) + ")";
                        sqlSource = "(SELECT * FROM " + rewrite.Text(table.SchemaObject) +
                            " AS [branchSource]" + hints + " WHERE " + condition + ")";
                    }
                }
                string qualifier = Quote((table.Alias ?? table.SchemaObject.BaseIdentifier).Value);
                if (sqlSource != null)
                {
                    rewrite.Edit(table.StartOffset, table.FragmentLength, sqlSource + " AS " + qualifier);
                    if (table.Alias == null)
                        query.Accept(new QualifiedReferences(rewrite, query, table, qualifier));
                }
                if (eligible && rewrite.Selection?.IncludeBranchColumns == true && topLevel.Contains(query))
                    AppendBranchColumns(query, qualifier, source);
            }

            private sealed class QualifiedReferences : TSqlFragmentVisitor
            {
                private readonly QueryRewrite rewrite;
                private readonly QuerySpecification outer;
                private readonly SchemaObjectName target;
                private readonly string alias;

                internal QualifiedReferences(QueryRewrite rewrite, QuerySpecification outer, NamedTableReference table, string alias)
                {
                    this.rewrite = rewrite;
                    this.outer = outer;
                    target = table.SchemaObject;
                    this.alias = alias;
                }

                public override void ExplicitVisit(QuerySpecification node)
                {
                    // An unaliased source of the same name in a subquery binds its own columns.
                    if (node != outer && NamedTables(node.FromClause).Any(table => table.Alias == null &&
                        Same(table.SchemaObject.BaseIdentifier, target.BaseIdentifier) &&
                        Same(table.SchemaObject.SchemaIdentifier, target.SchemaIdentifier))) return;
                    base.ExplicitVisit(node);
                }

                public override void Visit(ColumnReferenceExpression node) =>
                    Qualify(node.MultiPartIdentifier?.Identifiers, isStar: false);

                public override void Visit(SelectStarExpression node) =>
                    Qualify(node.Qualifier?.Identifiers, isStar: true);

                private void Qualify(IList<Identifier> parts, bool isStar)
                {
                    if (parts == null) return;
                    int qualifierParts = isStar ? parts.Count : parts.Count - 1;
                    if (qualifierParts < 2 ||
                        !Same(parts[qualifierParts - 1], target.BaseIdentifier) ||
                        !Same(parts[qualifierParts - 2], target.SchemaIdentifier)) return;
                    Identifier last = parts[qualifierParts - 1];
                    rewrite.Edit(parts[0].StartOffset, last.StartOffset + last.FragmentLength - parts[0].StartOffset, alias);
                }

                private static bool Same(Identifier a, Identifier b) =>
                    string.Equals(a?.Value ?? "dbo", b?.Value ?? "dbo", StringComparison.OrdinalIgnoreCase);
            }

            private void AppendBranchColumns(QuerySpecification query, string qualifier, Source source)
            {
                if (query.UniqueRowFilter == UniqueRowFilter.Distinct || query.GroupByClause != null ||
                    query.HavingClause != null || query.SelectElements.Count == 0) return;
                var aggregate = new AggregateProjection();
                foreach (SelectElement element in query.SelectElements) element.Accept(aggregate);
                if (aggregate.Found) return;

                var selectedColumns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                bool selectAll = false;
                foreach (SelectElement element in query.SelectElements)
                {
                    if (element is SelectStarExpression star &&
                        (star.Qualifier == null || Quote(star.Qualifier.Identifiers.Last().Value) == qualifier))
                        selectAll = true;
                    if (!(element is SelectScalarExpression scalar)) continue;
                    string name = scalar.ColumnName?.Value ??
                        (scalar.Expression as ColumnReferenceExpression)?.MultiPartIdentifier?.Identifiers.LastOrDefault()?.Value;
                    if (name != null) selectedColumns.Add(name);
                }
                string columns = selectAll || selectedColumns.Contains("BranchID")
                    ? "" : ", " + qualifier + ".[BranchID] AS [BranchID]";
                if (!selectedColumns.Contains("BranchName") && !(selectAll && source.View))
                {
                    columns += ", (SELECT COALESCE(NULLIF(LTRIM(RTRIM(b.[BranchNameArabic])),N'')," +
                        "NULLIF(LTRIM(RTRIM(b.[BranchNameEnglish])),N''),CONVERT(nvarchar(30),b.ID))" +
                        " FROM dbo.tblBranches b WHERE b.ID = " + qualifier + ".[BranchID]) AS [BranchName]";
                }
                SelectElement last = query.SelectElements.Last();
                if (columns.Length != 0) rewrite.Edit(last.StartOffset + last.FragmentLength, 0, columns);
            }

            private sealed class AggregateProjection : TSqlFragmentVisitor
            {
                private static readonly HashSet<string> Names = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    "SUM", "COUNT", "COUNT_BIG", "MIN", "MAX", "AVG", "STDEV", "STDEVP",
                    "VAR", "VARP", "CHECKSUM_AGG", "GROUPING", "GROUPING_ID"
                };

                internal bool Found { get; private set; }

                public override void Visit(FunctionCall node)
                {
                    if (node.OverClause == null && Names.Contains(node.FunctionName.Value)) Found = true;
                }

                public override void ExplicitVisit(ScalarSubquery node) { }
            }
        }

        private sealed class Writes : TSqlFragmentVisitor
        {
            private readonly QueryRewrite rewrite;

            internal Writes(QueryRewrite rewrite) => this.rewrite = rewrite;

            public override void ExplicitVisit(CreateProcedureStatement node) { }
            public override void ExplicitVisit(AlterProcedureStatement node) { }
            public override void ExplicitVisit(CreateTriggerStatement node) { }
            public override void ExplicitVisit(AlterTriggerStatement node) { }
            public override void ExplicitVisit(CreateViewStatement node) { }
            public override void ExplicitVisit(AlterViewStatement node) { }

            public override void ExplicitVisit(InsertSpecification node)
            {
                var target = node.Target as NamedTableReference;
                CheckWrite(Find(target));
                base.ExplicitVisit(node);
            }

            public override void ExplicitVisit(UpdateSpecification node)
            {
                ScopeTarget(node, node.Target as NamedTableReference, node.FromClause, node.WhereClause);
                if (FindTarget(node.Target as NamedTableReference, node.FromClause).source != null &&
                    node.SetClauses.OfType<AssignmentSetClause>().Any(clause =>
                        string.Equals(clause.Column?.MultiPartIdentifier?.Identifiers.LastOrDefault()?.Value, "BranchID",
                            StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("لا يمكن تغيير الفرع التابع له السجل.");
                base.ExplicitVisit(node);
            }

            public override void ExplicitVisit(DeleteSpecification node)
            {
                ScopeTarget(node, node.Target as NamedTableReference, node.FromClause, node.WhereClause);
                base.ExplicitVisit(node);
            }

            public override void ExplicitVisit(MergeSpecification node)
            {
                Source source = Find(node.Target as NamedTableReference);
                CheckWrite(source);
                if (source != null && node.ActionClauses.Select(clause => clause.Action).OfType<UpdateMergeAction>()
                    .SelectMany(action => action.SetClauses).OfType<AssignmentSetClause>().Any(clause =>
                        string.Equals(clause.Column?.MultiPartIdentifier?.Identifiers.LastOrDefault()?.Value, "BranchID",
                            StringComparison.OrdinalIgnoreCase)))
                    throw new InvalidOperationException("لا يمكن تغيير الفرع التابع له السجل.");
                if (source != null && !rewrite.Administration)
                {
                    var table = (NamedTableReference)node.Target;
                    string qualifier = Quote((node.TableAlias ?? table.Alias ?? table.SchemaObject.BaseIdentifier).Value);
                    string predicate = rewrite.WritePredicate(qualifier + ".[BranchID]");
                    foreach (MergeActionClause clause in node.ActionClauses)
                    {
                        if (!(clause.Action is UpdateMergeAction) && !(clause.Action is DeleteMergeAction)) continue;
                        if (clause.SearchCondition != null)
                        {
                            BooleanExpression old = clause.SearchCondition;
                            rewrite.Edit(old.StartOffset, 0, "(");
                            rewrite.Edit(old.StartOffset + old.FragmentLength, 0, ") AND " + predicate);
                        }
                        else
                        {
                            TSqlParserToken then = clause.ScriptTokenStream.Take(clause.Action.FirstTokenIndex)
                                .Last(token => token.Offset >= node.StartOffset && token.TokenType == TSqlTokenType.Then);
                            rewrite.Edit(then.Offset, 0, "AND " + predicate + " ");
                        }
                    }
                }
                base.ExplicitVisit(node);
            }

            private static (Source source, NamedTableReference table) FindTarget(NamedTableReference target, FromClause from)
            {
                if (target == null) return (null, null);
                NamedTableReference table = NamedTables(from).FirstOrDefault(candidate =>
                    string.Equals(candidate.Alias?.Value, target.SchemaObject.BaseIdentifier.Value,
                        StringComparison.OrdinalIgnoreCase)) ?? target;
                return (Find(table), table);
            }

            private void ScopeTarget(TSqlFragment query, NamedTableReference target, FromClause from, WhereClause where)
            {
                var (source, table) = FindTarget(target, from);
                CheckWrite(source);
                if (source == null || rewrite.Administration) return;
                string qualifier = Quote((table.Alias ?? table.SchemaObject.BaseIdentifier).Value);
                rewrite.Where(query, where, rewrite.WritePredicate(qualifier + ".[BranchID]"));
            }

            private void CheckWrite(Source source)
            {
                if (rewrite.Administration && source != null && !source.ManagementWrite)
                    throw new InvalidOperationException("فرع الإدارة غير مخوّل بإضافة أو تعديل أو حذف سجلات " + source.Name + ".");
            }
        }
    }
}
