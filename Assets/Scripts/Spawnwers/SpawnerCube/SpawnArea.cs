using System.Collections.Generic;
using UnityEngine;

public class SpawnArea : MonoBehaviour
{
    [SerializeField] private List<SpawnPoint> _spawnPoints;

    public Vector3 DefinePosition()
    {
        int randomPoint = Random.Range(0, _spawnPoints.Count);

        return _spawnPoints[randomPoint].transform.position;
    }
}
