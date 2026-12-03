using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using Caliburn.Micro;
using FreePIE.GUI.Shells;
using Microsoft.Extensions.DependencyInjection;

namespace FreePIE.GUI.Result
{
    public class ResultFactory : IResultFactory
    {
        private readonly IServiceProvider serviceProvider;

        public ResultFactory(IServiceProvider serviceProvider)
        {
            this.serviceProvider = serviceProvider;
        }

        public ShowDialogResult<TModel> ShowDialog<TModel>() where TModel : ShellPresentationModel
        {
            return serviceProvider.GetRequiredService<ShowDialogResult<TModel>>();
        }

        public FileDialogResult ShowFileDialog(string title, string filter, FileDialogMode mode)
        {
            return ShowFileDialog(title, filter, mode, null);
        }

        public FileDialogResult ShowFileDialog(string title, string filter, FileDialogMode mode, string fileName)
        {
            return new FileDialogResult(title, filter, mode, fileName);
        }

        public MessageBoxResult ShowMessageBox(string caption, string text, MessageBoxButton buttons)
        {
            return new MessageBoxResult(caption, text, buttons);
        }

        public IResult Cancel()
        {
            return new CancelResult();
        }

        public IResult Close()
        {
            return serviceProvider.GetRequiredService<CloseResult>();
        }

        public IResult CloseApp()
        {
            return serviceProvider.GetRequiredService<CloseAppResult>();
        }

        public IEnumerable<IResult> Coroutinify(IEnumerable<IResult> results, System.Action cancelCallback)
        {
            return results.Select(r =>
                {
                    if (r is CancelResult)
                        cancelCallback();

                    return r;
                });
        }
    }
}
