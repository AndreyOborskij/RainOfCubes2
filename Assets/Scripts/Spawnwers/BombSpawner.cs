using UnityEngine;

public class BombSpawner : BaseSpawner<Bomb>
{
    private Transform _position;

    public ElementType Type => ElementType.Bomb;

    public void DefinePosition(Transform position)
    {
        _position = position;

        Spawn();
    }

    protected override void ActivateElement(Bomb bomb)
    {
        base.ActivateElement(bomb);

        bomb.transform.position = _position.position;
    }
}

