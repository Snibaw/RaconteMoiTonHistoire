using System.Collections.Generic;
using UnityEngine;

public class ObjectPool<T> where T : Component
{
    private readonly T prefab;
    private readonly Transform parent;

    private readonly Queue<T> pool = new Queue<T>();
    private readonly List<T> activeObjects = new List<T>();

    public ObjectPool( T prefab, Transform parent = null )
    {
        this.prefab = prefab;
        this.parent = parent;
    }

    public T Get()
    {
        T obj;

        if (pool.Count > 0)
        {
            obj = pool.Dequeue();
        }
        else
        {
            obj = Object.Instantiate( prefab, parent );
        }

        obj.gameObject.SetActive( true );
        activeObjects.Add( obj );

        return obj;
    }

    public List<T> Get( int count )
    {
        while (activeObjects.Count > count)
        {
            int lastIndex = activeObjects.Count - 1;
            T obj = activeObjects[lastIndex];

            activeObjects.RemoveAt(lastIndex);

            obj.gameObject.SetActive(false);
            pool.Enqueue(obj);
        }
        
        while (activeObjects.Count < count)
        {
            Get();
        }
        
        for (int i = 0; i < activeObjects.Count; i++)
        {
            activeObjects[i].transform.SetSiblingIndex(i);
        }

        return activeObjects;
    }

    public void Release(T obj)
    {
        if (!activeObjects.Remove(obj))
            return;

        obj.gameObject.SetActive(false);
        pool.Enqueue(obj);
    }

    public void Clear()
    {
        foreach (T obj in activeObjects)
        {
            Object.Destroy(obj.gameObject);
        }

        activeObjects.Clear();

        while (pool.Count > 0)
        {
            T obj = pool.Dequeue();
            Object.Destroy(obj.gameObject);
        }
    }
}