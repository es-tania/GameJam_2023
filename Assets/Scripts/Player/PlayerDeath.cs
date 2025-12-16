using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public bool isDead = false;
    //hauteur max et min du joueur
    [SerializeField] private float deathHeightMin = -10f;
    [SerializeField] private float deathHeightMax = 10f;

    //à modifier (declencher animation de mort et menu)
    private void KillPlayer()
    {
        isDead = true;
        Destroy(gameObject);
        Time.timeScale = 0;
    }

    //tue le joueur si il n'est pas dans les limites
    private void Update()
    {
        if (transform.position.y < deathHeightMin || transform.position.y > deathHeightMax)
        {
            KillPlayer();
        }
    }

    //tue le joueur si il touche un missile ou un obstacle
    private void OnCollisionEnter2D(UnityEngine.Collision2D collision)
    {
        //affiche le tag de l'objet de collision avec Debug.Log
        Debug.Log(collision.gameObject.tag);
        if (collision.gameObject.CompareTag("Missile")||collision.gameObject.CompareTag("Obstacle"))
        {
            KillPlayer();
        }
    }

}
    