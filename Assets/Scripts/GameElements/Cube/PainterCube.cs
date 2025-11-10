using UnityEngine;

public class PainterCube : MonoBehaviour
{
    [SerializeField] private Material _standartColor;

    public void ChangeColor(Cube cube)
    {
        Color color = Random.ColorHSV();

        cube.SetColor(color);
    }

    public void ResetChanges(Cube cube)
    {
        cube.SetColor(_standartColor.color);
    }
}