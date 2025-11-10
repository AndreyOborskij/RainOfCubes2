using UnityEngine;

public class CounterCube : Counter<Cube> 
{
    [SerializeField] private CubeSpawner _cubeSpawner;

    private void Awake()
    {
        _spawner = _cubeSpawner;
    }
}