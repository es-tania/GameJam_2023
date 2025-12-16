using UnityEngine;
using UnityEngine.SceneManagement;

public class Destroy : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Collider2D c;
    [SerializeField] private bool isVisible = true;

    private void OnMouseDown()
    {
        Color spriteColor = spriteRenderer.color;
        if (isVisible)
        {
            spriteColor.a = 0.5f;
        }
        else
        {
            spriteColor.a = 1f;
        }
        isVisible = !isVisible;
        c.enabled = isVisible;
        spriteRenderer.color = spriteColor;
    }
}
