using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private float _radius = 100f;
    private float _force = 500f;

    public void Activate()
    {
        Explode();
    }

    public void Explode()
    {
        foreach (Rigidbody explodebleObject in GetExplodableObject())
            explodebleObject.AddExplosionForce(_force , transform.position, _radius);
    }

    private List<Rigidbody> GetExplodableObject()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, _radius);

        List<Rigidbody> cubes = new();

        foreach (Collider hit in hits)
        {
            if (hit.attachedRigidbody != null)
                cubes.Add(hit.attachedRigidbody);
        }

        return cubes;
    }
}
