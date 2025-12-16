using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissileBehavior : MonoBehaviour
{
    [SerializeField] public float speed = 5f;


    private Rigidbody2D rb2D;
    [SerializeField] private bool isReversed = false;
    private Vector3 offset;

    void Start()
    {
        rb2D = GetComponent<Rigidbody2D>();

    }

    void Update()
    {
        if (!isReversed)
        {
            rb2D.velocity = new Vector2(-1 * speed, 0);
        }
        else
        {
            rb2D.velocity = new Vector2(speed, 0); // Inversion de la direction
        }

        if (transform.position.x < -5)
        {
            Destroy(gameObject);
        }
    }

    public void ReverseMissile()
    {
        isReversed = !isReversed;

        // Inverser le visuel en effectuant une symétrie horizontale
        Vector3 newScale = transform.localScale;
        newScale.x *= -1;
        transform.localScale = newScale;
    }

    private void OnMouseDown()
    {
        ReverseMissile();
        // Calcul de l'offset entre le clic de la souris et le centre du GameObject
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - mousePosition;
    }

    private void OnMouseDrag()
    {
        if (gameObject.tag == "Missile_Ally")
        {
            // Suivre la position de la souris tout en maintenant l'offset
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = new Vector3(mousePosition.x + offset.x, mousePosition.y + offset.y, transform.position.z);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameObject.tag == "Missile_Ally" && collision.gameObject.CompareTag("Missile"))
        {
            Destroy(collision.gameObject);
        }
    }
}
