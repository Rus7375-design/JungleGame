using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.SceneManagement;

public class PooledObject : MonoBehaviour
{
    public ObjectPool<GameObject> pool;
    bool released;

    void OnEnable() { released = false; }

    public void Release()
    {
        if (released || !gameObject.activeSelf) return;   
        released = true;
        pool.Release(gameObject);
    }
}

public static class Pools
{
    static readonly Dictionary<GameObject, ObjectPool<GameObject>> pools = new();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Init()
    {
        pools.Clear();
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    static void OnSceneLoaded(Scene s, LoadSceneMode m) { pools.Clear(); }

    public static GameObject Get(GameObject prefab, Vector3 pos, Quaternion rot)
    {
        if (!pools.TryGetValue(prefab, out ObjectPool<GameObject> pool))
        {
            ObjectPool<GameObject> created = null;
            created = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    GameObject go = Object.Instantiate(prefab);
                    go.AddComponent<PooledObject>().pool = created;
                    go.SetActive(false);
                    return go;
                },
                actionOnGet: null,
                actionOnRelease: go => go.SetActive(false),
                actionOnDestroy: go => Object.Destroy(go),
                collectionCheck: true, defaultCapacity: 20, maxSize: 100);
            pools[prefab] = pool = created;
        }

        GameObject obj = pool.Get();
        obj.transform.SetPositionAndRotation(pos, rot);
        obj.SetActive(true);   
        return obj;
    }
}