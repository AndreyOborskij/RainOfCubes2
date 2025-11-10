using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private float _radius = 100f;
    private float _force = 500f;

    private Collider[] _hits = new Collider[50];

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
        int hitCount = Physics.OverlapSphereNonAlloc(transform.position, _radius, _hits);

        List<Rigidbody> cubes = new();

        for (int i = 0; i< hitCount; i++)
        {
            Collider hit = _hits[i];

            if(hit.attachedRigidbody != null)
                cubes.Add(hit.attachedRigidbody);
        }

        return cubes;
    }
}
