using System;
using System.Collections;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions{
    public static partial class DelayedCallUtility{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        [AutoStaticsCleanup]
        private static DelayedCallUtility.DelayedCallRunner _runner;

        #endregion

        #region Constructors

        #endregion

        #region Unity Methods

        #endregion

        #region Public Methods

        /// <summary>
        /// Schedules an <see cref="Action"/> to be invoked after a specified delay in seconds.
        /// </summary>
        /// <param name="action">The <see cref="Action"/> to invoke after the delay.</param>
        /// <param name="delaySeconds">The number of seconds to wait before invoking <paramref name="action"/>.</param>
        /// <returns>
        /// A <see cref="DelayedCall"/> handle that can be used to cancel the delayed invocation 
        /// before it occurs.
        /// </returns>
        /// <remarks>
        /// The delayed action will be executed even if the original MonoBehaviour that requested the delay is disabled or destroyed. 
        /// <para>
        /// To cancel the delayed action before it runs, call <see cref="DelayedCall.Cancel"/> on the returned handle.
        /// </para>
        /// </remarks>
        public static DelayedCallHandle DelayCall(Action action, float delaySeconds){
            EnsureRunnerExists();
            var delayedCall = new DelayedCallHandle();
            delayedCall.Coroutine = _runner.StartCoroutine(DelayRoutine(action, delaySeconds, delayedCall));
            return delayedCall;
        }

        /// <summary>
        /// Schedules an <see cref="Action"/> to be invoked after a specified number of frames.
        /// </summary>
        /// <param name="action">The <see cref="Action"/> to invoke after the frame delay.</param>
        /// <param name="framesToWait">The number of frames to wait before invoking <paramref name="action"/>.</param>
        /// <returns>
        /// A <see cref="DelayedCall"/> handle that can be used to cancel the delayed invocation before it occurs.
        /// </returns>
        /// <remarks>
        /// The delayed action will execute even if the original MonoBehaviour is disabled or destroyed.
        /// <para>
        /// To cancel the delayed action before it runs, call <see cref="DelayedCall.Cancel"/> on the returned handle.
        /// </para>
        /// </remarks>
        public static DelayedCallHandle DelayCallByFrame(Action action, int framesToWait){
            EnsureRunnerExists();
            var delayedCall = new DelayedCallHandle();
            delayedCall.Coroutine = _runner.StartCoroutine(DelayRoutineFrames(action, framesToWait, delayedCall));
            return delayedCall;
        }


        #endregion

        #region Private & Protected Methods

        /// <summary>
        /// Ensures the persistent runner object exists.
        /// </summary>
        private static void EnsureRunnerExists(){
            if(_runner != null) return;

            var go = new GameObject("[DelayedCallUtility]");
            UnityEngine.Object.DontDestroyOnLoad(go);
            _runner = go.AddComponent<DelayedCallUtility.DelayedCallRunner>();
        }

        private static IEnumerator DelayRoutine(Action action, float delay, DelayedCallHandle handle)
        {
            yield return new WaitForSeconds(delay);

            if (handle.IsCancelled) yield break; // stop if cancelled

            try
            {
                action?.Invoke();
            }
            catch (NullReferenceException)
            {
                // ignore gracefully
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DelayedCallUtility] Exception in delayed call - {ex.Message}");
            }
        }

        private static IEnumerator DelayRoutineFrames(Action action, int frameCount, DelayedCallHandle handle)
        {
            for (int i = 0; i < frameCount; i++)
                yield return null;

            if (handle.IsCancelled) yield break; // stop if cancelled

            try
            {
                action?.Invoke();
            }
            catch (NullReferenceException)
            {
                // ignore gracefully
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[DelayedCallUtility] Exception in delayed call (frames) - {ex.Message}");
            }
        }

        internal static void StopCoroutineSafe(Coroutine coroutine)
        {
            if (_runner != null && coroutine != null)
                _runner.StopCoroutine(coroutine);
        }


        #endregion

        #region Event Trigger Methods

        #endregion

        #region Nested Class

        private class DelayedCallRunner : MonoBehaviour{
        }

        public class DelayedCallHandle
        {
            internal Coroutine Coroutine; // the coroutine running the delayed call
            internal bool IsCancelled;    // track if cancelled

            public void Cancel()
            {
                IsCancelled = true;
                if (Coroutine != null)
                    DelayedCallUtility.StopCoroutineSafe(Coroutine);
            }
        }
        #endregion


    }
}