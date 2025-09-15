using UnityEngine;
using UnityEngine.SceneManagement;


public class ResultUIManager:MonoBehaviour
{
    public void OnRestartButton()
    {
      SceneManager.LoadScene("GameScene");   //GameSceneに切り替える
    }

    public void OnTitleButton()
    {
      SceneManager.LoadScene("TitleScene");   //TitleSceneに切り替える
    }
}
