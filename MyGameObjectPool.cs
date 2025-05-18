using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace HelperExtensions{
    public class MyGameObjectPool{

        private GameObject objectPrefab;
        private Transform parent;
        
        private ObjectPool<GameObject> objectPool;
        private List<GameObject> objectsList;


        public MyGameObjectPool(GameObject _objectPrefab, Transform _parent){
            objectPrefab = _objectPrefab;
            parent = _parent;
            objectPool = new ObjectPool<GameObject>(InstantiateObject, OnObject, OnReleased,OnDestroy);
            objectsList = new List<GameObject>();
        }

        private GameObject InstantiateObject()
        {
            GameObject newObject = Object.Instantiate(objectPrefab, parent);
            objectsList.Add( newObject );
            return newObject;
        }

        void OnObject(GameObject obj)
        {
            obj.SetActive(true);
        }

        void OnReleased(GameObject obj)
        {
            obj.SetActive(false);
        }

        void OnDestroy(GameObject obj)
        {
            objectsList.Remove(obj);
        }

        public GameObject GetObject(){
            return objectPool.Get();
        }

        public void ReleaseObject(GameObject _gameObject){
            if (_gameObject.activeSelf){
                objectPool.Release(_gameObject);
            }
        }

        public void ReleaseObjectForce(GameObject _gameObject)
        {
            objectPool.Release(_gameObject);
        }

        public void ReleaseAll()
        {
            foreach(GameObject obj in GetAllObjects())
            {
                ReleaseObject(obj);
            }
        }

        public List<GameObject> GetAllObjects()
        {
            objectsList.RemoveAll(item => item == null);
            return objectsList;
        }
        public List<GameObject> GetActiveObjects()
        {
            objectsList.RemoveAll(item => item == null);
            return objectsList.FindAll(obj => obj.activeInHierarchy);
        }
        public List<GameObject> GetActiveObjectsSelf()
        {
            objectsList.RemoveAll(item => item == null);
            return objectsList.FindAll(obj => obj.activeSelf);
        }
        public List<GameObject> GetInactiveObjects()
        {
            objectsList.RemoveAll(item => item == null);
            return objectsList.FindAll(obj => !obj.activeInHierarchy);
        }

    }
}
