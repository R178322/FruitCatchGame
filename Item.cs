using UnityEngine;

public class Item : MonoBehaviour
{
    public int score = 10;


    void OnTriggerEnter2D(Collider2D collision)
    {
      if (collision.CompareTag("Player"))
      {
        GameManager.Instance.AddScore(score);
        Destroy(gameObject);
      }
    }
}
