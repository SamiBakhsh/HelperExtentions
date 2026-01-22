using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace HelperExtensions{
    /// <summary>
/// Provides a simple reusable object pooling system for Unity <see cref="GameObject"/> instances.
/// This pool instantiates objects from a prefab, reuses them instead of destroying them,
/// and keeps track of all created objects for bulk operations such as releasing or querying
/// active and inactive objects.
///
/// <para>
/// This class is useful for optimizing performance when frequently spawning and despawning
/// the same type of GameObject (for example: bullets, enemies, UI elements, or effects).
/// </para>
///
/// <example>
/// Example usage:
/// <code>
/// public class BulletSpawner : MonoBehaviour
/// {
///     [SerializeField] private GameObject bulletPrefab;
///     [SerializeField] private Transform bulletParent;
///
///     private MyGameObjectPool pool;
///
///     void Awake()
///     {
///         pool = new MyGameObjectPool(bulletPrefab, bulletParent);
///     }
///
///     void Fire()
///     {
///         GameObject bullet = pool.GetObject(MyGameObjectPool.SiblingSort.SetAsLastSibling);
///         bullet.transform.position = transform.position;
///     }
///
///     void ClearAllBullets()
///     {
///         pool.ReleaseAll();
///     }
/// }
/// </code>
/// </example>
/// </summary>
public class MyGameObjectPool
{
    private GameObject objectPrefab;
    private Transform parent;

    private ObjectPool<GameObject> objectPool;
    private List<GameObject> objectsList;

    /// <summary>
    /// Initializes a new instance of the <see cref="MyGameObjectPool"/> class using the given prefab
    /// and parent transform.
    /// </summary>
    /// <param name="_objectPrefab">
    /// The prefab that will be instantiated when the pool needs to create new objects.
    /// </param>
    /// <param name="_parent">
    /// The parent transform under which all pooled objects will be placed in the hierarchy.
    /// </param>
    public MyGameObjectPool(GameObject _objectPrefab, Transform _parent)
    {
        objectPrefab = _objectPrefab;
        parent = _parent;
        objectPool = new ObjectPool<GameObject>(InstantiateObject, OnObject, OnReleased, OnDestroy);
        objectsList = new List<GameObject>();
    }

    /// <summary>
    /// Instantiates a new <see cref="GameObject"/> from the prefab and registers it in the pool list.
    /// This method is called internally by the underlying <see cref="ObjectPool{T}"/> when more
    /// objects are required.
    /// </summary>
    /// <returns>
    /// A newly instantiated <see cref="GameObject"/> parented under the configured transform.
    /// </returns>
    private GameObject InstantiateObject()
    {
        GameObject newObject = Object.Instantiate(objectPrefab, parent);
        objectsList.Add(newObject);
        return newObject;
    }

    /// <summary>
    /// Callback invoked when an object is taken from the pool.
    /// Activates the object before use.
    /// </summary>
    /// <param name="obj">The object being retrieved from the pool.</param>
    void OnObject(GameObject obj)
    {
        obj.SetActive(true);
    }

    /// <summary>
    /// Callback invoked when an object is released back to the pool.
    /// Deactivates the object so it is no longer visible or updated in the scene.
    /// </summary>
    /// <param name="obj">The object being released to the pool.</param>
    void OnReleased(GameObject obj)
    {
        obj.SetActive(false);
    }

    /// <summary>
    /// Callback invoked when an object is destroyed by the pool system.
    /// Removes the object from internal tracking.
    /// </summary>
    /// <param name="obj">The object being permanently destroyed.</param>
    void OnDestroy(GameObject obj)
    {
        objectsList.Remove(obj);
    }

    /// <summary>
    /// Retrieves a GameObject from the pool and activates it.
    /// If no inactive objects are available, a new one is instantiated.
    /// </summary>
    /// <returns>An active <see cref="GameObject"/> ready for use.</returns>
    public GameObject GetObject()
    {
        return objectPool.Get();
    }

    /// <summary>
    /// Retrieves a GameObject from the pool, activates it, and optionally adjusts its sibling order
    /// within the parent transform.
    /// </summary>
    /// <param name="siblingSort">
    /// Determines whether the object should be placed as the first or last sibling in the hierarchy.
    /// </param>
    /// <returns>An active <see cref="GameObject"/> ready for use.</returns>
    public GameObject GetObject(SiblingSort siblingSort)
    {
        GameObject obj = objectPool.Get();

        switch (siblingSort)
        {
            case SiblingSort.SetAsFirstSibling:
                obj.transform.SetAsFirstSibling();
                break;

            case SiblingSort.SetAsLastSibling:
                obj.transform.SetAsLastSibling();
                break;
        }

        return obj;
    }

    /// <summary>
    /// Releases a GameObject back to the pool only if it is currently active.
    /// </summary>
    /// <param name="_gameObject">The object to release.</param>
    public void ReleaseObject(GameObject _gameObject)
    {
        if (_gameObject.activeSelf)
        {
            objectPool.Release(_gameObject);
        }
    }

    /// <summary>
    /// Forces a GameObject to be released back to the pool regardless of its current active state.
    /// </summary>
    /// <param name="_gameObject">The object to release.</param>
    public void ReleaseObjectForce(GameObject _gameObject)
    {
        objectPool.Release(_gameObject);
    }

    /// <summary>
    /// Releases all tracked GameObjects back to the pool.
    /// </summary>
    public void ReleaseAll()
    {
        foreach (GameObject obj in GetAllObjects())
        {
            ReleaseObject(obj);
        }
    }

    /// <summary>
    /// Releases all GameObjects in the provided list back to the pool.
    /// </summary>
    /// <param name="_gameObjectsToRelease">The list of objects to release.</param>
    public void ReleaseAll(List<GameObject> _gameObjectsToRelease)
    {
        foreach (GameObject obj in _gameObjectsToRelease)
        {
            ReleaseObject(obj);
        }
    }

    /// <summary>
    /// Returns all GameObjects that were created by this pool, including active and inactive ones.
    /// Any destroyed (null) references are removed before returning.
    /// </summary>
    /// <returns>
    /// A <see cref="List{GameObject}"/> containing all tracked pooled objects.
    /// </returns>
    public List<GameObject> GetAllObjects()
    {
        objectsList.RemoveAll(item => item == null);
        return objectsList;
    }

    /// <summary>
    /// Returns a list of GameObjects that are active in the scene hierarchy.
    /// </summary>
    /// <returns>
    /// A <see cref="List{GameObject}"/> containing only GameObjects from <c>objectsList</c>
    /// that have <c>activeInHierarchy</c> set to <c>true</c>.
    /// </returns>
    /// <remarks>
    /// A GameObject's <c>activeInHierarchy</c> property is <c>true</c> only if the GameObject itself
    /// is active (<c>activeSelf == true</c>) and all of its parent GameObjects in the hierarchy are also active.
    /// </remarks>
    public List<GameObject> GetActiveObjects()
    {
        objectsList.RemoveAll(item => item == null);
        return objectsList.FindAll(obj => obj.activeInHierarchy);
    }

    /// <summary>
    /// Returns a list of GameObjects that are both non-null and marked as active themselves,
    /// regardless of their parents' active state.
    /// </summary>
    /// <returns>
    /// A <see cref="List{GameObject}"/> containing only GameObjects from <c>objectsList</c>
    /// that have <c>activeSelf</c> set to <c>true</c>.
    /// </returns>
    public List<GameObject> GetActiveObjectsSelf()
    {
        objectsList.RemoveAll(item => item == null);
        return objectsList.FindAll(obj => obj.activeSelf);
    }

    /// <summary>
    /// Returns a list of GameObjects that are inactive in the scene hierarchy.
    /// </summary>
    /// <returns>
    /// A <see cref="List{GameObject}"/> containing GameObjects that are not active in hierarchy.
    /// </returns>
    public List<GameObject> GetInactiveObjects()
    {
        objectsList.RemoveAll(item => item == null);
        return objectsList.FindAll(obj => !obj.activeInHierarchy);
    }

    /// <summary>
    /// Specifies how a pooled object should be positioned in the transform sibling order
    /// when retrieved from the pool.
    /// </summary>
    public enum SiblingSort
    {
        /// <summary>
        /// Places the object as the first child of the parent transform.
        /// </summary>
        SetAsFirstSibling,

        /// <summary>
        /// Places the object as the last child of the parent transform.
        /// </summary>
        SetAsLastSibling,
    }
}

}
