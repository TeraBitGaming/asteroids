using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class AsteroidController : MonoBehaviour
{
    private Rigidbody2D rb2d;

    [SerializeField]
    private float forceMax = 2f;

    [SerializeField]
    private float torqueMax = 2f;

    private GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameManager.instance.getPlayer();
        rb2d = gameObject.GetComponent<Rigidbody2D>();
        rb2d.AddForce(new Vector2(Random.Range(forceMax, -forceMax), Random.Range(forceMax, -forceMax)) * getPlayerVector2Position());
        rb2d.AddTorque(Random.Range(torqueMax, -torqueMax));
    }
    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Bullet")
        {
            Destroy(collision.gameObject);
            GameManager.instance.getScore();
            Destroy(gameObject);
        }

        if(collision.gameObject.tag == "Player")
        {
            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }

    private Vector2 getPlayerVector2Position()
    {
        return player.GetComponent<Transform>().position;
    }
}
