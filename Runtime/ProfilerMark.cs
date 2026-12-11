using System;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.Profiling;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions{
    /// <summary>
    /// Utility class for creating and managing Unity profiler markers with optional timing logs.
    /// Supports manual begin/end profiling and scoped profiling using <c>using</c> statements.
    /// </summary>
    public static partial class ProfilerMark{

        #region Public Fields

        #endregion

        #region Serialized Fields

        #endregion

        #region Private & Protected Fields

        /// <summary>
        /// Stores created <see cref="ProfilerMarker"/> instances keyed by marker name to avoid duplication.
        /// </summary>
        [AutoStaticsCleanup]
        private static Dictionary<string, ProfilerMarker> Markers = new();

        /// <summary>
        /// Stores timing <see cref="Stopwatch"/> instances per marker name to measure elapsed time.
        /// </summary>
        [AutoStaticsCleanup]
        private static Dictionary<string, Stopwatch> Timers = new();

        #endregion


        #region Constructors

        #endregion

        #region Unity Methods

        #endregion


        #region Public Methods

        /// <summary>
        /// Begins a profiling sample for the specified marker name.
        /// If the marker doesn't exist, it is created and cached.
        /// Also starts a stopwatch for measuring elapsed time.
        /// </summary>
        /// <param name="name">The name of the profiling marker.</param>
        public static void Begin(string name){
            if(!Markers.TryGetValue(name, out var marker)){
                marker = new ProfilerMarker(name);
                Markers[name] = marker;
            }

            if(!Timers.TryGetValue(name, out var stopwatch)){
                stopwatch = new Stopwatch();
                Timers[name] = stopwatch;
            }

            stopwatch.Restart();
            marker.Begin();
        }

        /// <summary>
        /// Ends a profiling sample started with the specified marker name.
        /// Also logs the elapsed time since <see cref="Begin"/> was called.
        /// </summary>
        /// <param name="name">The name of the profiling marker to end.</param>
        public static void End(string name){
            if(Markers.TryGetValue(name, out var marker)){
                marker.End();
            }

            if(Timers.TryGetValue(name, out var stopwatch)){
                stopwatch.Stop();
                UnityEngine.Debug.Log($"[ProfileMark] '{name}' took {stopwatch.Elapsed.TotalMilliseconds:F2} ms");
            }
        }

        /// <summary>
        /// Begins a scoped profiling sample using a <c>using</c> block.
        /// The profiling marker is automatically ended when the scope exits.
        /// Also logs the elapsed time on scope disposal.
        /// </summary>
        /// <param name="name">The name of the profiling marker.</param>
        /// <returns>An <see cref="IDisposable"/> that ends the profiling sample when disposed.</returns>
        /// <example>
        ///<code>
        ///using (ProfilerMark.Scope("Scoped Calculation"))
        ///{
        ///    //Your Code Here//
        ///}</code>
        /// </example>
        public static IDisposable Scope(string name){
            Begin(name);
            return new ScopeTimer(name);
        }


        /// <summary>
        /// Internal class that ends a profiling sample when disposed.
        /// Used by <see cref="Scope(string)"/> to ensure proper cleanup in scoped profiling.
        /// </summary>
        private class ScopeTimer : IDisposable{
            /// <summary>
            /// The name of the profiling marker to end.
            /// </summary>
            private readonly string name;

            /// <summary>
            /// Constructs a new <see cref="ScopeTimer"/> for the given marker name.
            /// </summary>
            /// <param name="name">The name of the profiling marker.</param>
            public ScopeTimer(string name){
                this.name = name;
            }

            /// <summary>
            /// Ends the profiling sample and logs the elapsed time.
            /// Called automatically at the end of a <c>using</c> block.
            /// </summary>
            public void Dispose(){
                End(name);
            }
        }

        #endregion

        #region Private & Protected Methods

        #endregion


        #region Event Trigger Methods

        #endregion

    }
}