using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using MyBox;

namespace HelperExtensions
{
    public class MainThreadDispatcher : Singleton<MainThreadDispatcher>
    {

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields
        private static readonly ConcurrentQueue<Action> _executionQueue = new ConcurrentQueue<Action>();
        #endregion


        #region Constructors

        #endregion

        #region Unity Methods
        private void Update()
        {
            while (_executionQueue.TryDequeue(out var action))
            {
                action.Invoke();
            }
        }
        #endregion


        #region Public Methods
        
        public void RunOnMainThread(Action action)
        {
            if (action == null) throw new ArgumentNullException(nameof(action));
            _executionQueue.Enqueue(action);
        }

        public Task<T> RunOnMainThread<T>(Func<T> func)
        {
            var tcs = new TaskCompletionSource<T>();
            RunOnMainThread(() =>
            {
                try
                {
                    tcs.SetResult(func());
                }
                catch (Exception ex)
                {
                    tcs.SetException(ex);
                }
            });
            return tcs.Task;
        }
        #endregion

        #region Private & Protected Methods

        #endregion


        #region Event Trigger Methods

        #endregion

    }
}
