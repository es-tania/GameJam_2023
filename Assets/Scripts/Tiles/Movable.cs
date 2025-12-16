using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Movable : MonoBehaviour
{
    private Vector3 offset; // Offset entre le clic de la souris et le centre du GameObject

    private void OnMouseDown()
    {

        if (gameObject.tag == "Missile_Ally")
        {
            // Effectuer la rotation (par exemple, rotation de 180 degrés autour de l'axe X)
            transform.Rotate(Vector2.up, 180.0f);
            Debug.Log("missile ally");
        }
        // Calcul de l'offset entre le clic de la souris et le centre du GameObject
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        offset = transform.position - mousePosition;
    }

    private void OnMouseDrag()
    {
        // Suivre la position de la souris tout en maintenant l'offset
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        transform.position = new Vector3(mousePosition.x + offset.x, mousePosition.y + offset.y, transform.position.z);
    }
}
