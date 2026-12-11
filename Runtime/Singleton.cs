using System;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace HelperExtensions
{
	public abstract partial class Singleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		protected virtual bool AllowAutoCreation => true;
		
		public static T Instance
		{
			get
			{
				if (_instance == null)
				{
					// Try to find existing instance
					_instance = FindAnyObjectByType<T>(FindObjectsInactive.Include);

					// Only auto-create if allowed
					if (_instance == null)
					{
						// Check if T allows auto-creation
						if (typeof(T).IsSubclassOf(typeof(Singleton<T>)))
						{
							var tempGO = new GameObject(typeof(T).Name);
							var tempInstance = tempGO.AddComponent<T>();

							// Only keep it if AllowAutoCreation is true
							var singletonComponent = tempInstance as Singleton<T>;
							if (singletonComponent != null && singletonComponent.AllowAutoCreation)
							{
								_instance = tempInstance;
								Debug.Log($"Singleton of type {typeof(T).Name} not found. Automatically created.");
							}
							else
							{
								Destroy(tempGO);
								Debug.LogWarning($"Singleton of type {typeof(T).Name} not found and auto-creation is disabled.");
							}
						}
					}
				}

				return _instance;
			}
		}
		[AutoStaticsCleanup]
		private static T _instance;

		
		/// <summary>
		/// Initializes the singleton instance of the current class.
		/// Ensures only one instance exists and optionally makes it persistent across scenes.
		/// </summary>
		/// <param name="persistent">If true, the singleton will not be destroyed on scene load.</param>
		protected void InitializeSingleton(bool persistent = false)
		{
			// If no instance exists yet, assign this instance as the singleton.
			if (_instance == null)
			{
				_instance = (T)Convert.ChangeType(this, typeof(T));

				// If persistence is requested, prevent this instance from being destroyed on scene load.
				if (persistent)
					DontDestroyOnLoad(_instance);
			}
			// If another instance already exists and it's not this one, destroy this duplicate.
			else if (_instance != this)
			{
				Debug.LogWarning($"Another instance of Singleton<{typeof(T).Name}> detected on GO {name}. Destroyed", gameObject);
				Destroy(this);
			}
			// If the instance is already set and it's this one, apply persistence if requested.
			else
			{
				if (persistent)
					DontDestroyOnLoad(_instance);
			}
		}

	}
}