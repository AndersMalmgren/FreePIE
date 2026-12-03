using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using FreePIE.Core.Plugins.MemoryMapping;

namespace FreePIE.WorkerHost
{
    // Runs a worker from the plugins in its own process until FreePIE exits.
    // Arguments: the FreePIE process id, the assembly qualified name of the worker type and the arguments for the worker
    public static class Program
    {
        private const string PluginFolder = "plugins";

        public static void Main(string[] args)
        {
            AppDomain.CurrentDomain.AssemblyResolve += LoadFromPluginFolder;
            Run(args);
        }

        // Not inlined, the plugins assembly must be resolved after the handler is added
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void Run(string[] args)
        {
            try
            {
                var processChecker = new ProcessAliveChecker(int.Parse(args[0]));
                using (var worker = (IWorker)Activator.CreateInstance(Type.GetType(args[1], true)))
                {
                    while (processChecker.IsAlive)
                        worker.Execute(args.Skip(2));
                }
            }
            catch (Exception)
            {
                // The worker ends when FreePIE has exited or the worker fails, there is no one to report to
            }
        }

        private static Assembly LoadFromPluginFolder(object sender, ResolveEventArgs args)
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, PluginFolder, new AssemblyName(args.Name).Name + ".dll");

            return File.Exists(path) ? Assembly.LoadFrom(path) : null;
        }
    }
}
