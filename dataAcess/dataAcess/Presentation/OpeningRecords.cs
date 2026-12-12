using System;
using System.Data;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

namespace dataAcess.Presentation
{
    public sealed class OpeningRecords
    {
        private readonly Dispatcher dispatcher;
        private readonly System.Windows.Forms.Control owner;
        private CancellationTokenSource pending;

        public OpeningRecords(Dispatcher dispatcher, System.Windows.Forms.Control owner = null)
        {
            this.dispatcher = dispatcher;
            this.owner = owner;
        }

        public async Task LoadAsync(Func<CancellationToken, Task<DataTable>> read, Action<DataTable> bind)
        {
            using var operation = OperationProgress.Begin(owner);
            Cancel();
            using var request = new CancellationTokenSource();
            pending = request;
            try
            {
                var table = await read(request.Token).ConfigureAwait(false);
                await dispatcher.InvokeAsync(() =>
                {
                    if (request.IsCancellationRequested)
                    {
                        table?.Dispose();
                        return;
                    }
                    pending = null;
                    bind(table);
                });
            }
            catch (Exception) when (request.IsCancellationRequested)
            {
                // A refresh, document navigation or close took precedence.
            }
            finally
            {
                await dispatcher.InvokeAsync(() =>
                {
                    if (ReferenceEquals(pending, request)) pending = null;
                });
            }
        }

        public void Cancel()
        {
            var request = pending;
            pending = null;
            request?.Cancel();
        }
    }
}
