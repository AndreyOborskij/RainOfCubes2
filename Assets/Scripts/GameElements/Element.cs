using System;
using UnityEngine;

public abstract class Element : MonoBehaviour
{
    protected float _lifeTime;
    private float _minLifeTime = 2f;
    private float _maxLifeTime = 5f;

    public event Action<Element> Dead;

    public virtual void Init()
    {
        _lifeTime = UnityEngine.Random.Range(_minLifeTime, _maxLifeTime);
    }

    protected void InvokeDead()
    {
        Dead?.Invoke(this);
    }

}