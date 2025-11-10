using System;
using UnityEngine;

public class CubeSpawner : BaseSpawner<Cube>
{
    [SerializeField] private SpawnArea _spawner;

    private float _repeatRate = 1f;
    private float _startTime = 0.0f;

    public event Action<Transform> Deactivated;

    public ElementType Type => ElementType.Cube;

    private void Start()
    {
        InvokeRepeating(nameof(Spawn), _startTime, _repeatRate);
    }

    protected override void ActivateElement(Cube cube)
    {
        base.ActivateElement(cube); 

        cube.transform.position = _spawner.DefinePosition();
    }

    protected override void DeactivateElement(Cube cube)
    {
        base.DeactivateElement(cube); 

        Deactivated?.Invoke(cube.transform);
    }
}
