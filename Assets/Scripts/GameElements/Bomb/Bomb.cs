using UnityEngine;

public class Bomb : Element
{
    [SerializeField] private Explosion _explosion;
    [SerializeField] private PainterBomb _painterBomb;

    public override void Init()
    {
        base.Init();
        _painterBomb.ChangeAlphaValue(this, _lifeTime);
    }  

    public void Destroyed()
    {
        _explosion.Activate();
        InvokeDead();
    }
}

