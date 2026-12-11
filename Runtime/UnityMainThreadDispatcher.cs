using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions
{

    /// <summary>
    /// A utility class that facilitates running actions on the Unity main thread from background threads.
    /// </summary>
    /// <remarks>
    /// Unity's API requires that most of its operations are performed on the main thread. This class provides a way
    /// to safely queue actions that need to be executed on the main thread, ensuring that they run correctly without
    /// blocking or causing threading issues.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Example usage of UnityMainThreadDispatcher
    /// UnityMainThreadDispatcher.Instance().Enqueue(() =>
    /// {
    ///     // This code will run on the main thread
    ///     Debug.Log("This is executed on the main thread.");
    /// });
    /// </code>
    /// </example>
    public partial class UnityMainThreadDispatcher : MonoBehaviour
    {

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields
        [AutoStaticsCleanup]
        private static ConcurrentQueue<Action> _executionQueue = new ConcurrentQueue<Action>();
        [AutoStaticsCleanup]
        private static UnityMainThreadDispatcher _instance;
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

        /// <summary>
        /// Gets the singleton instance of the <see cref="UnityMainThreadDispatcher"/> class.
        /// </summary>
        /// <returns>
        /// The singleton instance of the <see cref="UnityMainThreadDispatcher"/> class.
        /// </returns>
        public static UnityMainThreadDispatcher Instance()
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("MainThreadDispatcher");
                _instance = go.AddComponent<UnityMainThreadDispatcher>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }

        /// <summary>
        /// Enqueues an action to be executed on the Unity main thread.
        /// </summary>
        /// <param name="action">
        /// The action to be executed on the main thread.
        /// </param>
        /// <remarks>
        /// Actions enqueued with this method will be executed during the next frame's update loop.
        /// </remarks>
        public void Enqueue(Action action)
        {
            _executionQueue.Enqueue(action);
        }
        #endregion

        #region Private & Protected Methods

        #endregion


        #region Event Trigger Methods

        #endregion

    }
}
