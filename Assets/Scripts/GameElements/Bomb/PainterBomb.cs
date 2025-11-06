using System.Collections;
using UnityEngine;

public class PainterBomb : MonoBehaviour
{
    private float _transparent = 0f;
    private float _opaque = 1f;
    private Material _material;

    public void ChangeAlphaValue(Bomb bomb, float changeTime)
    {
        if (bomb.TryGetComponent<Renderer>(out Renderer renderer))
        {
            _material = renderer.material;
        }
        
        StartCoroutine(FadeOut(bomb, _material, changeTime));
    }

    private IEnumerator FadeOut(Bomb bomb,Material bombMaterial,float duration)
    {
        Color startColor = bombMaterial.color;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;

            Color newColor = startColor;

            newColor.a = Mathf.Lerp(_opaque, _transparent, t);
            bombMaterial.color = newColor;

            yield return null;
        }

        Color finalColor = bombMaterial.color;
        finalColor.a = _transparent;
        bombMaterial.color = finalColor;

        bomb.Destroyed();
    }
}
