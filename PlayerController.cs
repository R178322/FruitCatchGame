using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController:MonoBehaviour
{
    public float speed = 5f;   //最高速度
    public float acceleration = 20f;   //加速率
    public float deceleration = 2f;   //減速
    public float limitX = 9f;   //Player移動範囲設定

    private float currentSpeed = 0f;

    void Update()   //プレイヤー移動
    {
      //キーボード左右入力orスマホを傾けると値を取得
      float input = Application.isEditor ? Input.GetAxis("Horizontal") : Input.acceleration.x;

      //float input = Input.acceleration.x;   //スマホの傾きに応じて値を取得

      if (input != 0)
      {
        //キーを押すと以下が適用
        currentSpeed = Mathf.MoveTowards(currentSpeed, input * speed, acceleration * Time.deltaTime);
      }
      else
      {
        //キー入力がない場合にのみ適用
        currentSpeed = Mathf.MoveTowards(currentSpeed, 0, deceleration * Time.deltaTime);
      }

      transform.Translate(Vector2.right * currentSpeed * Time.deltaTime);   //オブジェクトを動かす


      //Playerの移動を制限する
      Vector2 pos = transform.position;   //Playerの座標を取得
      if (pos.x <= -limitX || pos.x >= limitX)   //Playerが移動制限上限位置以上にいるなら
      {
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);   //移動制限以内にx座標の値を収める

        currentSpeed = 0f;   //画面端なら慣性を消す
      }
      
      transform.position = pos;   //オブジェクトのX軸を修正した値になるようにする
    }




    void OnTriggerEnter2D(Collider2D other)   //アイテムに触れたときの処理
    {
      if(other.CompareTag("Item"))   //アイテムタグのアイテムに触れたときの処理
      {
        Item item = other.GetComponent<Item>();   //Itemコンポーネントの値を取得
        
        if(item != null)
        {
          GameManager.Instance.AddScore(item.score);   //アイテムごとのScore変数に応じてスコアを加算
        }

        Destroy(other.gameObject);   //アイテムを消去
        Debug.Log("Catch!!");
      }

      if(other.CompareTag("Bomb"))   //Bombタグのアイテムに触れたときの処理
      {
        //Time.timeScale = 0;   //止める
        SceneManager.LoadScene("ResultScene");   //ResultSceneに切り替える
        Debug.Log("GameOver!!");
      }
    }
}
