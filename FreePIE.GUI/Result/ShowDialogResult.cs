using System;
using Caliburn.Micro;

namespace FreePIE.GUI.Result
{
    public class ShowDialogResult<TModel> : Result
    {
        private readonly IWindowManager windowManager;
        private readonly TModel model;
        private Action<TModel> configure;

        public ShowDialogResult(IWindowManager windowManager, TModel model)
        {
            this.windowManager = windowManager;
            this.model = model;
        }

        public ShowDialogResult<TModel> Configure(Action<TModel> configure)
        {
           this.configure = configure;
           return this;
        }

        // The result completes when the dialog is closed, so the next result in the coroutine can read the model
        public override async void Execute(CoroutineExecutionContext context)
        {
            if(configure != null)
                configure(model);

            await windowManager.ShowDialogAsync(model);

            base.Execute(context);
        }

        public TModel Model { get { return model; } }
    }
}
