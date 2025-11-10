using System.Collections;
using UnityEngine;

public class Cube : Element
{
    [SerializeField] private Material _standartColor;
    [SerializeField] private PainterCube _painterCube;

    private Renderer _renderer;
    private bool _isChangeColor = false;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
    }

    public bool isChangeColor => _isChangeColor;
    public float LifeTime => _lifeTime;

    public void SetColor(Color color)
    {
        if (_renderer != null)
        {
            _renderer.material.color = color;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Floor floor))
        {
            ApplyColor();

            StartCoroutine(Countdown());
        }
    }

    private IEnumerator Countdown()
    {
        yield return new WaitForSeconds(_lifeTime);

        RestoreColor();

        InvokeDead();
    }

    private void ApplyColor()
    {
        if(isChangeColor == false)
        {
            _painterCube.ChangeColor(this);

            _isChangeColor = true;
        }
    }

    private void RestoreColor()
    {
        if (_isChangeColor == true) 
        {
            _painterCube.ResetChanges(this);

            _isChangeColor = false;
        }
    }
}
