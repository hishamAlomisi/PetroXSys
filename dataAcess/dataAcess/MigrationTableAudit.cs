using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Microsoft.SqlServer.TransactSql.ScriptDom;

namespace dataAcess
{
    // Read the definitions shipped in the migration itself. An IF TABLE IS NULL installer
    // alone cannot restore an index, column or constraint on an already existing table.
    internal sealed class MigrationTableAudit : TSqlFragmentVisitor
    {
        private readonly StringBuilder checks = new StringBuilder();
        internal readonly HashSet<string> Tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        internal string Sql => checks.ToString();
        internal static string Literal(string text) => "N'" + text.Replace("'", "''") + "'";
        internal static string Quote(string name) => "[" + name.Replace("]", "]]") + "]";
        internal static string Source(TSqlFragment item) => string.Concat(item.ScriptTokenStream
            .Skip(item.FirstTokenIndex).Take(item.LastTokenIndex - item.FirstTokenIndex + 1).Select(t => t.Text));
        private static string TableName(SchemaObjectName name) =>
            Quote(name.SchemaIdentifier?.Value ?? "dbo") + "." + Quote(name.BaseIdentifier.Value);
        private static string ObjectId(string name) => "OBJECT_ID(" + Literal(name) + ")";

        private void Fix(string condition, string statement) => checks.AppendLine("IF " + condition +
            " BEGIN EXEC(" + Literal(statement.TrimEnd(';')) + "); SET @changed=1; END;");

        public override void ExplicitVisit(CreateTableStatement node)
        {
            if (node.SchemaObjectName.BaseIdentifier.Value.StartsWith("#", StringComparison.Ordinal)) return;
            string table = TableName(node.SchemaObjectName);
            Tables.Add(table);
            Elements(table, node.Definition);
        }

        public override void ExplicitVisit(AlterTableAddTableElementStatement node) =>
            Elements(TableName(node.SchemaObjectName), node.Definition);

        private void Elements(string table, TableDefinition definition)
        {
            int blockStart = checks.Length;
            checks.AppendLine("IF " + ObjectId(table) + " IS NOT NULL BEGIN");
            int bodyStart = checks.Length;
            foreach (var column in definition.ColumnDefinitions)
            {
                string name = column.ColumnIdentifier.Value;
                string missing = "COL_LENGTH(" + Literal(table) + "," + Literal(name) + ") IS NULL";
                // These two aliases are added only for the alternate legacy account schema.
                if (table == "[dbo].[tblAccounts]" && (name == "FatherID" || name == "GroupNumber")) continue;
                Fix(missing, "ALTER TABLE " + table + " ADD " + Source(column));
                if (column.DefaultConstraint != null)
                    Constraint(table, name, column.DefaultConstraint);
                foreach (var constraint in column.Constraints) Constraint(table, name, constraint);
            }
            foreach (var constraint in definition.TableConstraints) Constraint(table, null, constraint);
            if (checks.Length == bodyStart) checks.Length = blockStart;
            else checks.AppendLine("END;");
        }

        private void Constraint(string table, string column, ConstraintDefinition constraint)
        {
            string name = constraint.ConstraintIdentifier?.Value;
            string id = ObjectId(table);
            string parentColumn = "COLUMNPROPERTY(" + id + "," + Literal(column ?? "") + ",'ColumnId')";
            string prefix = "ALTER TABLE " + table + " ADD " + (name == null ? "" : "CONSTRAINT " + Quote(name) + " ");
            string named = "parent_object_id=" + id + " AND name=" + Literal(name ?? "");
            if (constraint is DefaultConstraintDefinition value)
            {
                string field = column ?? value.Column.Value;
                string where = "parent_object_id=" + id + " AND parent_column_id=COLUMNPROPERTY(" + id + "," + Literal(field) + ",'ColumnId')";
                var expression = value.Expression;
                while (expression is ParenthesisExpression grouped) expression = grouped.Expression;
                if (expression is Literal || (expression is FunctionCall function && function.CallTarget == null && function.Parameters.Count == 0))
                {
                    // SQL Server encloses constant defaults in additional parentheses and may generate the constraint name.
                    checks.AppendLine("SET @defaultName=NULL; SELECT @defaultName=name,@definition=LTRIM(RTRIM(definition)) " +
                        "FROM sys.default_constraints WHERE " + where + ";");
                    checks.AppendLine("WHILE @defaultName IS NOT NULL AND LEFT(@definition,1)='(' AND RIGHT(@definition,1)=')' " +
                        "SET @definition=LTRIM(RTRIM(SUBSTRING(@definition,2,LEN(@definition)-2)));");
                    checks.AppendLine("IF @defaultName IS NOT NULL AND @definition COLLATE Latin1_General_CI_AS<>" + Literal(Source(expression)) +
                        " BEGIN SET @definition=" + Literal("ALTER TABLE " + table + " DROP CONSTRAINT ") +
                        "+QUOTENAME(@defaultName); EXEC(@definition); SET @changed=1; END;");
                }
                Fix("NOT EXISTS (SELECT 1 FROM sys.default_constraints WHERE " + where + ")",
                    prefix + "DEFAULT " + Source(value.Expression) + " FOR " + Quote(field));
            }
            else if (constraint is UniqueConstraintDefinition unique)
            {
                string[] fields = column == null ? unique.Columns.Select(x => x.Column.MultiPartIdentifier.Identifiers.Last().Value).ToArray() : new[] { column };
                string where = "object_id=" + id + (unique.IsPrimaryKey ? " AND is_primary_key=1" :
                    " AND is_unique=1 AND is_unique_constraint=1" + IndexKeys(id, fields));
                string columns = column == null ? string.Join(",",unique.Columns.Select(Source)) : Quote(column);
                Fix("NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE " + where + ")", prefix +
                    (unique.IsPrimaryKey ? "PRIMARY KEY" : "UNIQUE") + " (" + columns + ")");
            }
            else if (constraint is CheckConstraintDefinition check)
            {
                // Station/006 supersedes this upper bound, including on databases with excess stock.
                if (name == "CK_tblStation_Tanks_availableLiters") return;
                string where = name == null ? "parent_object_id=" + id + " AND parent_column_id=" + parentColumn : named;
                Fix("NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE " + where + ")", prefix + "CHECK (" + Source(check.CheckCondition) + ")");
                Trust(table, name, "sys.check_constraints", where);
            }
            else if (constraint is ForeignKeyConstraintDefinition foreign)
            {
                string ddl = Source(foreign);
                if (column != null)
                    ddl = (name == null ? "" : "CONSTRAINT " + Quote(name) + " ") + "FOREIGN KEY (" + Quote(column) + ") " +
                        ddl.Substring(ddl.IndexOf("REFERENCES", StringComparison.OrdinalIgnoreCase));
                string target = ObjectId(TableName(foreign.ReferenceTableName));
                string[] keys = column == null ? foreign.Columns.Select(c => c.Value).ToArray() : new[] { column };
                string fk = "f.parent_object_id=" + id + " AND f.referenced_object_id=" + target +
                    " AND f.delete_referential_action=" + ActionCode(foreign.DeleteAction) +
                    " AND f.update_referential_action=" + ActionCode(foreign.UpdateAction) +
                    " AND (SELECT COUNT(*) FROM sys.foreign_key_columns k WHERE k.constraint_object_id=f.object_id)=" + keys.Length;
                for (int i = 0; i < keys.Length; i++)
                    fk += " AND EXISTS (SELECT 1 FROM sys.foreign_key_columns k WHERE k.constraint_object_id=f.object_id AND k.constraint_column_id=" + (i + 1) +
                        " AND COL_NAME(k.parent_object_id,k.parent_column_id)=" + Literal(keys[i]) +
                        (foreign.ReferencedTableColumns.Count == 0 ? "" : " AND COL_NAME(k.referenced_object_id,k.referenced_column_id)=" + Literal(foreign.ReferencedTableColumns[i].Value)) + ")";
                string missing = "NOT EXISTS (SELECT 1 FROM sys.foreign_keys f WHERE " + fk + ")";
                if (name != null)
                    Fix(target + " IS NOT NULL AND " + missing + " AND EXISTS (SELECT 1 FROM sys.foreign_keys WHERE " + named + ")",
                        "ALTER TABLE " + table + " DROP CONSTRAINT " + Quote(name));
                Fix(target + " IS NOT NULL AND " + missing, "ALTER TABLE " + table + " WITH CHECK ADD " + ddl);
                // Desktop installers sometimes let SQL Server name the same foreign key.
                checks.AppendLine("SELECT @trust=" + Literal("ALTER TABLE " + table + " WITH CHECK CHECK CONSTRAINT ") +
                    "+QUOTENAME(f.name) FROM sys.foreign_keys f WHERE " + fk + " AND (f.is_disabled=1 OR f.is_not_trusted=1);" +
                    " IF @trust IS NOT NULL BEGIN EXEC(@trust); SET @changed=1; SET @trust=NULL; END;");
            }
        }

        private static int ActionCode(DeleteUpdateAction action)
        {
            switch (action)
            {
                case DeleteUpdateAction.Cascade: return 1;
                case DeleteUpdateAction.SetNull: return 2;
                case DeleteUpdateAction.SetDefault: return 3;
                default: return 0;
            }
        }

        private void Trust(string table, string name, string catalog, string where)
        {
            if (name != null)
                Fix("EXISTS (SELECT 1 FROM " + catalog + " WHERE " + where + " AND (is_disabled=1 OR is_not_trusted=1))",
                    "ALTER TABLE " + table + " WITH CHECK CHECK CONSTRAINT " + Quote(name));
        }

        private static string IndexKeys(string id, string[] keys, bool[] descending = null)
        {
            string from = " FROM sys.index_columns k WHERE k.object_id=" + id + " AND k.index_id=i.index_id";
            return " AND (SELECT COUNT(*)" + from + " AND k.key_ordinal>0)=" + keys.Length +
                string.Concat(keys.Select((k, pos) => " AND EXISTS (SELECT 1" + from + " AND k.key_ordinal=" + (pos + 1) +
                    " AND COL_NAME(k.object_id,k.column_id)=" + Literal(k) +
                    (descending == null ? "" : " AND k.is_descending_key=" + (descending[pos] ? "1" : "0")) + ")"));
        }

        public override void ExplicitVisit(CreateIndexStatement node)
        {
            if (node.OnName.BaseIdentifier.Value.StartsWith("#", StringComparison.Ordinal)) return;
            string table = TableName(node.OnName), id = ObjectId(table), name = node.Name.Value;
            string where = "i.object_id=" + id + " AND i.name=" + Literal(name);
            checks.AppendLine("IF " + id + " IS NOT NULL BEGIN");
            string definition = IndexKeys(id, node.Columns.Select(c => c.Column.MultiPartIdentifier.Identifiers.Last().Value).ToArray(),
                node.Columns.Select(c => c.SortOrder == SortOrder.Descending).ToArray()) +
                " AND is_unique=" + (node.Unique ? "1" : "0") + " AND has_filter=" + (node.FilterPredicate == null ? "0" : "1");
            if (node.FilterPredicate is BooleanIsNullExpression filter && filter.Expression is ColumnReferenceExpression field)
            {
                string predicate = field.MultiPartIdentifier.Identifiers.Last().Value + (filter.IsNot ? "ISNOTNULL" : "ISNULL");
                definition += " AND REPLACE(REPLACE(REPLACE(REPLACE(REPLACE(i.filter_definition,'[',''),']',''),'(',''),')',''),' ','')" +
                    " COLLATE Latin1_General_CI_AS=" + Literal(predicate);
            }
            foreach (var included in node.IncludeColumns)
                definition += " AND EXISTS (SELECT 1 FROM sys.index_columns k WHERE k.object_id=i.object_id AND k.index_id=i.index_id" +
                    " AND k.is_included_column=1 AND COL_NAME(k.object_id,k.column_id)=" + Literal(included.MultiPartIdentifier.Identifiers.Last().Value) + ")";
            Fix("EXISTS (SELECT 1 FROM sys.indexes i WHERE " + where + ") AND NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE " +
                where + definition + ")", "DROP INDEX " + Quote(name) + " ON " + table);
            Fix("NOT EXISTS (SELECT 1 FROM sys.indexes i WHERE " + where + ")", Source(node));
            Fix("EXISTS (SELECT 1 FROM sys.indexes i WHERE " + where + " AND i.is_disabled=1)",
                "ALTER INDEX " + Quote(name) + " ON " + table + " REBUILD");
            checks.AppendLine("END;");
        }
    }
}
