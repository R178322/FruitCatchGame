using UnityEngine;

[System.Serializable]
public class ItemData
{
    public GameObject Prefab;   //生成するプレハブ
    public int score;   //加算スコア
    public float spawnWeight;   //生成率
}
