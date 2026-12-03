using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Caliburn.Micro;
using FreePIE.Core.Services;
using FreePIE.GUI.CodeCompletion;
using FreePIE.GUI.Common.AvalonDock;
using FreePIE.GUI.Common.CommandLine;
using FreePIE.GUI.Common.CommandLine.Commands;
using FreePIE.GUI.Common.Strategies;
using FreePIE.GUI.Result;
using FreePIE.GUI.Shells;
using FreePIE.GUI.Shells.Curves;
using FreePIE.GUI.Views.Curves;
using FreePIE.GUI.Views.Main;
using FreePIE.GUI.Views.Main.Menu;
using FreePIE.GUI.Views.Script;
using FreePIE.GUI.Views.Script.Output;
using Microsoft.Extensions.DependencyInjection;
using ILog = FreePIE.Core.Common.ILog;
using Parser = FreePIE.GUI.Common.CommandLine.Parser;

namespace FreePIE.GUI.Bootstrap
{
    public class Bootstrapper : BootstrapperBase
    {
        private IServiceProvider serviceProvider;

        public Bootstrapper()
        {
            Initialize();
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        }

        protected override void Configure()
        {
            var collection = ServiceBootstrapper.Create();
            collection.AddSingleton<IWindowManager, WindowManager>();
            collection.AddTransient<IResultFactory, ResultFactory>();
            collection.AddTransient<IParser, Parser>();
            collection.AddTypeFactory<Command>();
            collection.AddTransient(typeof(ShowDialogResult<>));
            collection.AddTransient<CloseResult>();
            collection.AddTransient<CloseAppResult>();
            collection.AddTransient<ScriptDialogStrategy>();
            ConfigureViewModels(collection);
            ConfigurePanels(collection);
            serviceProvider = ServiceBootstrapper.Build(collection);

            TreatMissingGuardsAsAvailable();
            SetupCustomMessageBindings();
        }

        private static void ConfigureViewModels(IServiceCollection collection)
        {
            collection.AddSingleton<MainShellViewModel>();
            collection.AddSingleton<TrayIconViewModel>();
            collection.AddTransient<MainMenuViewModel>();
            collection.AddTransient<SettingsLoaderViewModel>();
            collection.AddTransient<CompletionPopupViewModel>();
            collection.AddTransient<ScriptEditorViewModel>();
            collection.AddFactory<ScriptEditorViewModel>();
            collection.AddTransient<CurveViewModel>();
            collection.AddFactory<CurveViewModel>();

            collection.AddTransient<AboutViewModel>();
            collection.AddTransient<BreakpointConditionViewModel>();
            collection.AddTransient<CurveSettingsViewModel>();
            collection.AddTransient<NewCurveViewModel>();
            collection.AddTransient<PluginHelpViewModel>();
            collection.AddTransient<PluginSettingsViewModel>();
        }

        private static void ConfigurePanels(IServiceCollection collection)
        {
            collection.AddTransient<PanelViewModel, ConsoleViewModel>();
            collection.AddTransient<PanelViewModel, ErrorsViewModel>();
            collection.AddTransient<PanelViewModel, WatchesViewModel>();
        }

        protected override void OnStartup(object sender, StartupEventArgs e)
        {
            Coroutine.BeginExecute(serviceProvider
                .GetRequiredService<SettingsLoaderViewModel>()
                .Load(OnSettingsLoaded)
                .ToList()
                .GetEnumerator());
        }

        private async void OnSettingsLoaded()
        {
            await DisplayRootViewForAsync<TrayIconViewModel>();
            await DisplayRootViewForAsync<MainShellViewModel>();
        }

        protected override object GetInstance(Type service, string key)
        {
            return serviceProvider.GetRequiredService(service);
        }

        protected override IEnumerable<object> GetAllInstances(Type service)
        {
            return serviceProvider.GetServices(service);
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            serviceProvider.GetRequiredService<ILog>().Error(e.ExceptionObject as Exception);
        }

        // ActionMessageCommand turns on EnforceGuardsDuringInvocation, and Caliburn.Micro 5.0.258 then throws for actions
        // without a guard. Other versions treat a missing guard as always available. Only set when the method is found,
        // ApplyAvailabilityEffect reads the method name whenever there is a guard
        private static void TreatMissingGuardsAsAvailable()
        {
            var prepareContext = ActionMessage.PrepareContext;
            ActionMessage.PrepareContext = context =>
            {
                prepareContext(context);

                if (context.Method != null && context.CanExecute == null)
                    context.CanExecute = () => true;
            };
        }

        private void SetupCustomMessageBindings()
        {
            DocumentContext.Init();
            MessageBinder.SpecialValues["$orignalsourcecontext"] = context =>
            {
                var args = context.EventArgs as RoutedEventArgs;
                if (args == null)
                {
                    return null;
                }

                var fe = args.OriginalSource as FrameworkElement;
                if (fe == null)
                {
                    return null;
                }

                return fe.DataContext;
            };
        }
    }
}
