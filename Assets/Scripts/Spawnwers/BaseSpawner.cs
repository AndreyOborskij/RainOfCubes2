using System;
using UnityEngine;
using UnityEngine.Pool;

public abstract class BaseSpawner<T> : MonoBehaviour where T : Element
{
    [SerializeField] private T _prefab;

    private ObjectPool<T> _pool;

    private int totalSpawned;
    private int created;
    private int active;

    public event Action<int> Created;
    public event Action<int, int> Activated;
    public event Action<int> Returned;

    private void Awake()
    {
        _pool = new ObjectPool<T>(
            createFunc: () => CreateObject(),
            actionOnGet: (T) => ActivateElement(T),
            actionOnRelease: (T) => DeactivateElement(T)
            );
    }

    public T Spawn()
    {
        return _pool.Get();
    }

    protected virtual void ActivateElement(T element)
    {
        element.gameObject.SetActive(true);
        element.Init();

        created++;
        active++;

        Activated?.Invoke(created, active);
    }

    protected virtual void DeactivateElement(T element)
    {
        element.gameObject.SetActive(false);
    }

    private T CreateObject()
    {
        var element = Instantiate(_prefab);
        element.Dead += ReturnElement;

        totalSpawned++;

        Created?.Invoke(totalSpawned);

        return element;
    }

    private void ReturnElement(Element element)
    {
        active--;

        Returned?.Invoke(active);

        _pool.Release((T)element);
    }
}


