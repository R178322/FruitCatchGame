using UnityEngine;

public class ItemSpawner:MonoBehaviour
{
    public GameObject[] itemPrefab;   //複数のアイテムを登録する
    public ItemData[] items;   //複数のアイテム情報の登録
    public float spawnInterval = 1.5f;   //生成間隔
    public float rangeX = 9f;   //X軸の範囲

    void Start()
    {
      InvokeRepeating("SpawnItem", 1f, spawnInterval);   //SpawnItem関数を1秒後に任意の間隔で呼び出す
    }

    void SpawnItem()
    {
      if(itemPrefab.Length == 0) return;

      ItemData selected = GetRandomItem();   //確率でアイテムを選ぶ

      float x = Random.Range(-rangeX, rangeX);   //横軸をランダムに決める

      Vector2 spawnPos = new Vector2(x, transform.position.y);   //スポナーのy軸を基準に生成位置を決める

      Instantiate(selected.Prefab, spawnPos, Quaternion.identity);   //アイテムを生成する
    }



    ItemData GetRandomItem()
    {
      float totalWeight = 0f;
      foreach (var item in items)
      {
        totalWeight += item.spawnWeight;   //Weightの合計値を算出
      }

      float r = Random.Range(0,totalWeight);   //特定の範囲で乱数の生成

      float sum = 0f;
      foreach (var item in items)
      {
        sum += item.spawnWeight;
        if (r <= sum)
             return item;
      }


      return items[0];
    }
}
