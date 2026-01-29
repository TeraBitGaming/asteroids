using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    void Awake()
    {
        instance = this;
    }

    [SerializeField]
    private GameObject player;

    private int score;

    public GameObject getPlayer()
    {
        return player;
    }

    public void getScore()
    {
        score++;
    }
}