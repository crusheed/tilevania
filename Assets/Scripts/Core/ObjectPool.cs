using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int poolSize = 16;

    private Queue<GameObject> pool;

    private void Awake()
    {
        InitializePool();
    }

    public void InitializePool()
    {
        if (prefab == null)
        {
            Debug.LogError("⚠️ Prefab no asignado en el ObjectPool.");
            return;
        }

        pool = new Queue<GameObject>();

        for (int i = 0; i < poolSize; i++)
        {
            GameObject obj = Instantiate(prefab);
            obj.SetActive(false);
            obj.transform.SetParent(transform);
            pool.Enqueue(obj);
        }
    }

    public GameObject GetObject(Vector3 position, Quaternion rotation)
    {
        if (pool.Count == 0)
        {
            // Si el pool está vacío, instanciamos uno nuevo
            GameObject extra = Instantiate(prefab);
            extra.SetActive(false);
            extra.transform.SetParent(transform);
            pool.Enqueue(extra);
        }

        GameObject obj = pool.Dequeue();
        obj.transform.SetPositionAndRotation(position, rotation);
        obj.SetActive(true);
        return obj;
    }

    public void ReturnObject(GameObject obj)
    {
        obj.SetActive(false);
        pool.Enqueue(obj);
    }
}