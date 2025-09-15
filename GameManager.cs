using UnityEngine;
using UnityEngine.UI;


public class GameManager:MonoBehaviour
{    
  public static GameManager Instance;
  public Text scoreText;
  private int score = 0;   //Score変数初期設定
  
  void Awake()
  {
    Instance = this;   //このスクリプトを他のスクリプトからでもアクセスできるようにする
  }

  public void AddScore(int amount)
  {
    score += amount;   //amountの数だけスコアを加算
    scoreText.text = "Score:" + score;   //スコア表示の更新
  }

  public int GetScore()
  {
    return score;
  }
}
