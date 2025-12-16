using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class MissileManager : MonoBehaviour
{

    [SerializeField] private GameObject missilePrefab;
    [SerializeField] private GameObject missileAllyPrefab;
    [SerializeField] private GameObject missileHearth;
    [SerializeField] private int spawnTimeFactor = 1;
    [SerializeField] private int numberOfMissileAtATime = 1;
    [SerializeField] private int spawnRateAllyMissile = 50;
    [SerializeField] private int spawnRateHeart = 10;
    [SerializeField] private int spawnTimeHeart = 15;
    [SerializeField] private int spawnTimeMissile = 5;


    void Start()
    {
        // Appeler la fonction Spawn Missile à partir de 0 seconde et la fonction SpawnHeart a partir de X seconde de jeu.
        Invoke("SpawnMissile", spawnTimeMissile);
        Invoke("SpawnHeart", spawnTimeHeart);
    }

    void SpawnHeart()
    {
        int probaHeart = Random.Range(1, 100);
        if (probaHeart <= spawnRateHeart)
        {
            Debug.Log("HEARTH SPAWN");
            Instantiate(missileHearth, new Vector2(-2, Random.Range(0.2f, 2.2f)), Quaternion.identity);
        }

        Invoke("SpawnHeart", Random.Range(5 / spawnTimeFactor, 10 / spawnTimeFactor));
    }
    // Fonction pour instancier un missile
    void SpawnMissile()
    {
        // Assurez-vous d'avoir un prefab de missile assign� dans l'inspecteur.
        if (missilePrefab != null)
        {
            // Instancier les missiles en random
            for (int i = 0; i < Random.Range(1, numberOfMissileAtATime); i++)
            {
                int probaMissile = Random.Range(1, 100);
                if(probaMissile > spawnRateAllyMissile)
                {
                    Instantiate(missilePrefab, new Vector2(30, Random.Range(0.2f, 2.2f)), Quaternion.identity);
                }   
                else
                {
                   Instantiate(missileAllyPrefab, new Vector2(-2, Random.Range(0.2f, 2.2f)), Quaternion.identity);
                }
            }
        }
        else
        {
            Debug.LogError("Prefab de missile non assign� dans le gestionnaire de missiles.");
        }

        Invoke("SpawnMissile", Random.Range(5 / spawnTimeFactor, 10/spawnTimeFactor));

    }
}
