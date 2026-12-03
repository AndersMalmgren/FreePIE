using System;
using FreePIE.Core.Common;
using FreePIE.Core.Common.Events;
using FreePIE.Core.Contracts;
using FreePIE.Core.Persistence;
using FreePIE.Core.Persistence.Paths;
using FreePIE.Core.Plugins;
using FreePIE.Core.ScriptEngine;
using FreePIE.Core.ScriptEngine.CodeCompletion;
using FreePIE.Core.ScriptEngine.Globals;
using FreePIE.Core.ScriptEngine.Globals.ScriptHelpers;
using FreePIE.Core.ScriptEngine.Python;
using FreePIE.Core.ScriptEngine.ThreadTiming;
using FreePIE.Core.ScriptEngine.ThreadTiming.Strategies;
using Microsoft.Extensions.DependencyInjection;

namespace FreePIE.Core.Services
{
    public static class ServiceBootstrapper
    {
        public static IServiceCollection Create()
        {
            var services = new ServiceCollection();
            AddFactories(services);

            AddScriptEngine(services);
            AddPersistance(services);
            AddGlobalsProviders(services);
            AddCommon(services);

            return services;
        }

        public static IServiceProvider Build(IServiceCollection services)
        {
            return services.BuildServiceProvider(new ServiceProviderOptions { ValidateOnBuild = true });
        }

        public static void AddFactories(IServiceCollection services)
        {
            services.AddTypeFactory<IPlugin>();
            services.AddTypeFactory<IScriptHelper>();
            services.AddTypeFactory<Timing>();
            services.AddFactory<IScriptEngine>();
        }

        private static void AddCommon(IServiceCollection services)
        {
            services.AddSingleton<IEventAggregator, EventAggregator>();
            services.AddTransient<IFileSystem, FileSystem>();
            services.AddTransient<FileSystem>();
            services.AddTransient<ILog, Log>();
        }

        private static void AddGlobalsProviders(IServiceCollection services)
        {
            services.AddTransient<IGlobalProvider, ScriptHelpersGlobalProvider>();
            services.AddTransient<IGlobalProvider, CurveGlobalProvider>();
        }

        private static void AddPersistance(IServiceCollection services)
        {
            services.AddSingleton<ISettingsManager, SettingsManager>();
            services.AddTransient<IPersistanceManager, PersistanceManager>();
            services.AddSingleton<IPluginInvoker, PluginInvoker>();

            services.AddTransient<IPortable, Portable>();
            services.AddTransient<PortablePaths>();
            services.AddTransient<UacCompliantPaths>();
            services.AddSingleton<IPaths>(provider => provider.GetRequiredService<IPortable>().IsPortable
                ? (IPaths)provider.GetRequiredService<PortablePaths>()
                : provider.GetRequiredService<UacCompliantPaths>());
        }

        private static void AddScriptEngine(IServiceCollection services)
        {
            services.AddTransient<IScriptEngine, PythonScriptEngine>();
            services.AddTransient<IScriptParser, PythonScriptParser>();
            services.AddTransient<ICodeCompletionProvider, CodeCompletionProvider>();
            services.AddTransient<IRuntimeInfoProvider, RuntimeInfoProvider>();
            services.AddTransient<IScriptInfoProvider, ScriptInfoProvider>();
            services.AddSingleton<IPythonRuntimeInfo, PythonRuntimeInfo>();
            services.AddSingleton<IThreadTimingFactory, ThreadTimingFactory>();
        }
    }
}
