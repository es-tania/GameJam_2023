using SDD.Events;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tiles : MonoBehaviour, IEventHandler
{
    [SerializeField] Transform NextTile;

    [SerializeField] private float speed = 5f;

    [SerializeField] private Rigidbody2D rb2D;

    private void Awake()
    {
        SubscribeEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeEvents();
    }

    // Update is called once per frame
    void Update()
    {
        rb2D.velocity = new Vector2(-1 * speed, 0);
    }

    public Transform getNextTile()
    {
        return NextTile;
    }

    public void SubscribeEvents()
    {
        EventManager.Instance.AddListener<GameSpeedChanged>(SpeedChanged);
    }

    public void UnsubscribeEvents()
    {
        EventManager.Instance.RemoveListener<GameSpeedChanged>(SpeedChanged);
    }

    protected virtual void SpeedChanged(GameSpeedChanged e)
    {
        speed = (float)e.speed;
    }
}
