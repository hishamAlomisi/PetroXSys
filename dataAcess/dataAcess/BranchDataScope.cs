using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace dataAcess
{
    public static class BranchDataScope
    {
        private static readonly AsyncLocal<Selection> Current = new AsyncLocal<Selection>();

        internal sealed class Selection
        {
            internal Selection(IReadOnlyCollection<long> branches, bool columns, bool referenceRecords, bool operationReport)
            {
                Branches = branches?.Where(id => id >= clsSettings.AdministrationBranchID)
                    .Distinct().OrderBy(id => id).ToArray() ?? Array.Empty<long>();
                IncludeBranchColumns = columns;
                IncludeReferenceRecords = referenceRecords;
                OperationReport = operationReport;
            }

            internal long[] Branches { get; }
            internal bool IncludeBranchColumns { get; }
            internal bool IncludeReferenceRecords { get; }
            internal bool OperationReport { get; }
        }

        private sealed class RestoreSelection : IDisposable
        {
            private readonly Selection previous;
            private bool disposed;

            internal RestoreSelection(Selection selection)
            {
                previous = Current.Value;
                Current.Value = selection;
            }

            public void Dispose()
            {
                if (disposed) return;
                Current.Value = previous;
                disposed = true;
            }
        }

        internal static Selection Active => clsSettings.IsAdministrationBranch ? Current.Value : null;
        internal static bool IsOperationReport => Current.Value?.OperationReport == true;

        public static IReadOnlyCollection<long> OperationBranches => Active?.Branches ?? Array.Empty<long>();

        public static IDisposable UseOperationBranches(IReadOnlyCollection<long> selectedBranches,
            bool includeBranchColumns = false, bool includeReferenceRecords = false, bool operationReport = false)
        {
            return new RestoreSelection(new Selection(selectedBranches, includeBranchColumns, includeReferenceRecords, operationReport));
        }

        public static IDisposable UseReferenceData() => new RestoreSelection(null);
    }
}
