using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using MyBox;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions
{
    public partial class MainThreadDispatcher : Singleton<MainThreadDispatcher>
    {

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields
        [AutoStaticsCleanup]
        private static ConcurrentQueue<Action> _executionQueue = new ConcurrentQueue<Action>();
        #endregion
        
        #region Constructors

        #endregion

        #region Unity Methods

        [RuntimeInitializeOnLoadMethod]
        private static void Initializer(){
            MainThreadDispatcher.Instance.InitializeSingleton(true);
        }
        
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
        
        #endregion

        #region Private & Protected Methods

        #endregion


        #region Event Trigger Methods

        #endregion

    }
}
