using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HelperExtensions{
    /// <summary>
    /// An asynchronous gate that guarantees only the latest pending request(s) are processed.
    /// 
    /// Depending on <see cref="PendingMode"/>, it can:
    /// - Allow only a single latest request globally (<see cref="PendingMode.SingleLatest"/>)
    /// - Allow one pending request per unique caller key (<see cref="PendingMode.OnePerCaller"/>)
    /// 
    /// Older requests are replaced and will never execute.
    /// </summary>
    /// <typeparam name="TKey">
    /// Identifier of the caller (e.g. player ID, object instance, request ID).
    /// </typeparam>
    /// <typeparam name="TArgs">
    /// Arguments passed to the async handler.
    /// </typeparam>
    /// <typeparam name="TResult">
    /// Result returned by the async handler.
    /// </typeparam>
    /// <remarks>
    /// This class does NOT cancel already running tasks.
    /// It only guarantees that outdated pending requests will not execute.
    /// </remarks>
    public sealed class LatestOnlyAsyncGate<TKey, TArgs, TResult>{

        #region Private Fields

        /// <summary>
        /// Ensures that only one processing loop runs at a time.
        /// </summary>
        private readonly SemaphoreSlim semaphore = new SemaphoreSlim(1, 1);

        /// <summary>
        /// The async handler invoked for each request.
        /// </summary>
        private readonly Func<TKey, TArgs, Task<TResult>> handler;

        /// <summary>
        /// Determines how pending requests are grouped and replaced.
        /// </summary>
        private readonly PendingMode mode;

        /// <summary>
        /// Synchronization lock for all shared state.
        /// </summary>
        private readonly object _lock = new object();

        /// <summary>
        /// Single pending request used in <see cref="PendingMode.SingleLatest"/>.
        /// </summary>
        private (TKey key, TArgs args, TaskCompletionSource<TResult> tcs)? singlePending;

        /// <summary>
        /// Pending requests mapped by key for <see cref="PendingMode.OnePerCaller"/>.
        /// </summary>
        private readonly Dictionary<TKey, (TArgs args, TaskCompletionSource<TResult> tcs)> pendingByKey;

        /// <summary>
        /// Tracks all keys that currently have a pending or running request.
        /// </summary>
        private readonly HashSet<TKey> pendingKeys = new();

        #endregion

        #region Constructor

        /// <summary>
        /// Creates a new async gate.
        /// </summary>
        /// <param name="handler">
        /// Async function that processes a request.
        /// </param>
        /// <param name="mode">
        /// Determines how pending requests are grouped and replaced.
        /// </param>
        /// <param name="comparer">
        /// Optional key comparer (used in <see cref="PendingMode.OnePerCaller"/>).
        /// </param>
        public LatestOnlyAsyncGate(Func<TKey, TArgs, Task<TResult>> handler, PendingMode mode = PendingMode.SingleLatest, IEqualityComparer<TKey> comparer = null){
            this.handler = handler ?? throw new ArgumentNullException(nameof(handler));
            this.mode = mode;

            if(this.mode == PendingMode.OnePerCaller){
                pendingByKey = new Dictionary<TKey, (TArgs, TaskCompletionSource<TResult>)>(comparer);
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Enqueues a request.
        /// 
        /// If a previous request exists for the same key (or globally in SingleLatest mode), it will be replaced and never executed.
        /// </summary>
        /// <param name="key">Caller identifier.</param>
        /// <param name="args">Arguments passed to the handler.</param>
        /// <returns>
        /// A task that completes when the handler finishes execution.
        /// </returns>
        public Task<TResult> Request(TKey key, TArgs args){
            var tcs = new TaskCompletionSource<TResult>(TaskCreationOptions.RunContinuationsAsynchronously);

            lock (_lock){
                if(mode == PendingMode.SingleLatest){
                    // Replace any previously queued request
                    singlePending = (key, args, tcs);
                } else{
                    // Replace any pending request for this key
                    pendingByKey[key] = (args, tcs);
                }

                pendingKeys.Add(key);
            }

            // Fire-and-forget processing loop
            _ = ProcessAsync();

            return tcs.Task;
        }

        /// <summary>
        /// Removes a pending (not yet executing) request for a specific key.
        /// </summary>
        /// <param name="key">Key to remove.</param>
        public void RemovePending(TKey key){
            lock (_lock){
                if(mode == PendingMode.SingleLatest){
                    if(singlePending.HasValue && EqualityComparer<TKey>.Default.Equals(singlePending.Value.key, key)){
                        singlePending = null;
                    }
                } else{
                    pendingByKey.Remove(key);
                }
            }
        }

        /// <summary>
        /// Checks whether a key currently has a pending or running request.
        /// </summary>
        /// <param name="key">Key to check.</param>
        /// <returns>True if the key has pending work.</returns>
        public bool HasPending(TKey key){
            lock (_lock){
                return pendingKeys.Contains(key);
            }
        }

        #endregion

        #region Private Methods

        /// <summary>
        /// Processes pending requests sequentially.
        /// Ensures only one processing loop runs at a time.
        /// </summary>
        private async Task ProcessAsync(){
            // Prevent concurrent processing loops
            if(!semaphore.Wait(0))
                return;

            try{
                while(true){
                    List<(TKey key, TArgs args, TaskCompletionSource<TResult> tcs)> batch;

                    lock (_lock){
                        if(mode == PendingMode.SingleLatest){
                            if(singlePending == null)
                                return;

                            batch = new() {singlePending.Value};

                            singlePending = null;
                        } else{
                            if(pendingByKey.Count == 0)
                                return;

                            batch = new();

                            foreach (var kv in pendingByKey){
                                batch.Add((kv.Key, kv.Value.args, kv.Value.tcs));
                            }

                            pendingByKey.Clear();
                        }
                    }

                    // Execute collected requests sequentially
                    foreach (var item in batch){
                        try{
                            var result = await handler(item.key, item.args);
                            item.tcs.SetResult(result);
                        } catch(Exception ex){
                            item.tcs.SetException(ex);
                        } finally{
                            // Clean up pending tracking if no newer request exists
                            lock (_lock){
                                bool stillQueued = mode == PendingMode.SingleLatest ? singlePending != null && EqualityComparer<TKey>.Default.Equals(singlePending.Value.key, item.key) : pendingByKey.ContainsKey(item.key);

                                if(!stillQueued){
                                    pendingKeys.Remove(item.key);
                                }
                            }
                        }
                    }
                }
            } finally{
                semaphore.Release();
            }
        }

        #endregion

    }

    /// <summary>
    /// Defines how pending async requests are grouped and replaced.
    /// </summary>
    public enum PendingMode{
        /// <summary>
        /// Only one pending request exists at any time.
        /// New requests replace the previous one globally.
        /// </summary>
        SingleLatest,

        /// <summary>
        /// One pending request per unique key.
        /// New requests replace previous ones for the same key only.
        /// </summary>
        OnePerCaller
    }
}