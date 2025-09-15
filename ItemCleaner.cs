using UnityEngine;

public class ItemCleaner:MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
      Destroy(other.gameObject);   //オブジェクトが触れたら消去する
      Debug.Log("削除した!!");
    }
}
