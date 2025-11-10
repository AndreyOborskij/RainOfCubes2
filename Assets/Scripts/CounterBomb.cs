using UnityEngine;

public class CounterBobm : Counter<Bomb>
{
    [SerializeField] private BombSpawner _bombSpawner;

    private void Awake()
    {
        _spawner = _bombSpawner;
    }
}