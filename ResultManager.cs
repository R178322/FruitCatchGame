using UnityEngine;
using UnityEngine.UI;

public class ResultManager:MonoBehaviour
{
    public Text scoreText;

    void Start()
    {
        int finalScore = GameManager.Instance.GetScore();
        scoreText.text = "Score:" + finalScore;   //リザルトテキストを最終スコアにする
    }
}
