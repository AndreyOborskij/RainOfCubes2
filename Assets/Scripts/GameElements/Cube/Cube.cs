using UnityEngine;

public class Cube : Element
{
    [SerializeField] private Material _standartColor;

    private Renderer _renderer;
    private bool _isChangeColor = false;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    public bool isChangeColor => _isChangeColor;
    public float LifeTime => _lifeTime;

    public void Destroyed()
    {
        InvokeDead();
    }

    public void SetColor(Color color)
    {
        if (_renderer != null)
        {
            _renderer.material.color = color;
        }
    }

    public void CanChangeColor(bool canChange)
    {
        _isChangeColor = canChange;
    }
}
