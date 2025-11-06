using System;
using UnityEngine;
using UnityEngine.Pool;

public abstract class BaseSpawner<T> : MonoBehaviour where T : Element
{
    [SerializeField] private T _prefab;

    private ObjectPool<T> _pool;

    public event Action Created;
    public event Action Activated;
    public event Action SpawnedTotal;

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

        Activated?.Invoke();
    }

    protected virtual void DeactivateElement(T element)
    {
        element.gameObject.SetActive(false);
    }

    private T CreateObject()
    {
        var element = Instantiate(_prefab);
        element.Dead += ReturnElement;

        Created?.Invoke();

        return element;
    }

    private void ReturnElement(Element element)
    {
        SpawnedTotal?.Invoke();

        _pool.Release((T)element);
    }
}


