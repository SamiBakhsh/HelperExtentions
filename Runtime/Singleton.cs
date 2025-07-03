using System;
using UnityEngine;

namespace HelperExtensions
{
	public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour
	{
		public static T Instance
		{
			get
			{
				if (_instance == null) _instance = FindFirstObjectByType<T>(FindObjectsInactive.Include);
				if (_instance == null)
				{
					_instance = new GameObject(typeof(T).Name).AddComponent<T>();
					Debug.Log("Singleton of type : " + typeof(T).Name + " not found on scene. Creating one automatically now");
				}

				return _instance;
			}
		}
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