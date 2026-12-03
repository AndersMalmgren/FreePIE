using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Caliburn.Micro;
using FreePIE.GUI.Result;

namespace FreePIE.GUI.Shells
{
    public abstract class ShellPresentationModel : Screen
    {
        public ShellPresentationModel(IResultFactory resultFactory)
        {
            Result = resultFactory;
        }
        
        public IResultFactory Result { get; private set; }

        public override Task<bool> CanCloseAsync(CancellationToken cancellationToken = default(CancellationToken))
        {
            var canClose = new TaskCompletionSource<bool>();
            Coroutine.BeginExecute(CanClose().GetEnumerator(), null, (s, e) => canClose.SetResult(!e.WasCancelled));
            return canClose.Task;
        }

        protected virtual IEnumerable<IResult> CanClose()
        {
            yield break;
        }
    }
}
