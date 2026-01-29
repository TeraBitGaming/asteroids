using UnityEngine;

public class AsteroidSpawner : MonoBehaviour
{
    [SerializeField]
    private int spawnCooldown = 120;

    [SerializeField]
    private GameObject asteroid;

    [SerializeField]
    private GameObject player;

    int cooldown = 0;

    // Update is called once per frame
    void Update()
    {
        if (cooldown < 0)
        {
            cooldown = spawnCooldown;
            spawnAsteroid();
        }
        else
        {
            cooldown--;
        }
    }

    private void spawnAsteroid()
    {
        Instantiate(asteroid, new Vector2(Random.Range(10f, -10f), Random.Range(10f, -10f)), Quaternion.identity);
    }
}
