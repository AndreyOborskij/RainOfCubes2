using UnityEngine;

public class LogicSpawn : MonoBehaviour
{
    [SerializeField] private CubeSpawner _cubeSpawner;
    [SerializeField] private BombSpawner _bombSpawner;

    private void OnEnable()
    {
        _cubeSpawner.Deactivated += DeterminePosition;
    }

    private void OnDisable()
    {
        _cubeSpawner.Deactivated -= DeterminePosition;
    }

    private void DeterminePosition(Transform position)
    {
        _bombSpawner.DefinePosition(position);
    }
}
