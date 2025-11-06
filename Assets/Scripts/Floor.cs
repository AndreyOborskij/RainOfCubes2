using System;
using UnityEngine;

public class Floor : MonoBehaviour
{
    public event Action<Cube> Bumped;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Cube cube))
        {
            Bumped?.Invoke(cube);
        }
    }
}
