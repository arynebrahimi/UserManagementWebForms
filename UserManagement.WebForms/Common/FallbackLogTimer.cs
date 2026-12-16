using System;
using System.Diagnostics;
using System.Threading;

namespace UserManagement.WebForms.Common
{
    public class FallbackLogTimer : IDisposable
    {
        private readonly FallbackLogProcessor _processor;

        private readonly object _syncRoot = new object();

        private Timer _timer;

        private int _isProcessing;

        public FallbackLogTimer(
            FallbackLogProcessor processor)
        {
            _processor = processor ??
                throw new ArgumentNullException(nameof(processor));
        }

        public void Start()
        {
            lock (_syncRoot)
            {
                if (_timer != null)
                    return;

                _timer = new Timer(
                    ProcessPendingLogs,
                    null,
                    TimeSpan.FromSeconds(15),
                    TimeSpan.FromMinutes(30));
            }
        }

        private void ProcessPendingLogs(object state)
        {
            if (Interlocked.Exchange(ref _isProcessing, 1) == 1)
                return;

            try
            {
                _processor.ProcessPendingFiles();
            }
            catch (Exception ex)
            {
                Trace.TraceError(
                    "Fallback timer processing failed: {0}",
                    ex.ToString());
            }
            finally
            {
                Interlocked.Exchange(ref _isProcessing, 0);
            }
        }

        public void Stop()
        {
            lock (_syncRoot)
            {
                if (_timer == null)
                    return;

                _timer.Dispose();
                _timer = null;
            }
        }

        public void Dispose()
        {
            Stop();
        }
    }
}