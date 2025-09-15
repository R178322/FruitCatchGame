using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager:MonoBehaviour
{
    public void StartGame()
    {
      SceneManager.LoadScene("GameScene");   //GameSceneに遷移する
    }

    public void QuitGame()
    {
      Application.Quit();   //アプリ終了
    }
}
