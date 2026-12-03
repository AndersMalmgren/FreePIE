using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;

namespace FreePIE.Core.Plugins.MemoryMapping
{
    public interface IWorker : IDisposable
    {
        void Execute(IEnumerable<string> arguments);
    }

    public class ProcessAliveChecker
    {
        readonly int processId;

        public ProcessAliveChecker(int processId)
        {
            this.processId = processId;
        }

        public bool IsAlive
        {
            get { return !Process.GetProcessById(processId).HasExited; }
        }
    }

    public class WorkerProcess<TWorker> : IDisposable where TWorker : IWorker, new()
    {
        private const string WorkerHostName = "FreePIE.WorkerHost.exe";

        private Process process;
        private string arguments;

        public WorkerProcess(string arguments = "")
        {
            this.arguments = arguments;
        }

        public bool IsAlive
        {
            get { return !process.HasExited; }
        }

        public void Start()
        {
            Restart();
        }

        public void Restart()
        {
            if (process != null)
                process.Dispose();

            var processStartInfo = new ProcessStartInfo(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, WorkerHostName))
            {
                Arguments = Process.GetCurrentProcess().Id + " " + typeof(TWorker).AssemblyQualifiedName.Quote() + " " + arguments
            };

            process = Process.Start(processStartInfo);

            if (process.HasExited)
                throw new Exception("Worker process terminated prematurely: " + typeof(TWorker).FullName);
        }

        public void Dispose()
        {
            if (process != null)
            {
                if(!process.HasExited)
                    process.Kill();
                process.Dispose();
            }
        }
    }
}