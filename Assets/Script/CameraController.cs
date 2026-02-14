using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("カメラ設定")]
    [Tooltip("スクロール速度（ワールド単位/秒）")]
    public float scrollSpeed = 2.0f; 

    // スクロールを停止するX座標
    private const float STOP_SCROLL_X = 205f;

    [Header("ゲームオーバー判定")]
    [Tooltip("Playerオブジェクトをここにドラッグ")]
    public Transform player; 
    [Tooltip("画面左端からGame Overとなるマージン（ビューポート座標: 0.0〜1.0）")]
    public float gameOverMargin = -0.1f; // 画面左端（0.0）より少し外に出たら

    // Update is called once per frame
    void Update()
    {
        // **追加: カメラのX座標がSTOP_SCROLL_Xに達したらスクロールを停止**
        if (transform.position.x < STOP_SCROLL_X)
        {
            transform.Translate(Vector3.right * scrollSpeed * Time.deltaTime);
        }
        else
        {
            // スクロール停止のデバッグログ
            if (scrollSpeed != 0) 
            {
                Debug.Log($"カメラがX座標 {STOP_SCROLL_X} に達しました。スクロールを停止します。");
                scrollSpeed = 0f; // 念のため、ここでは処理を分けています
            }
        }


        // 2. Playerが画面左側の外に出た場合のゲームオーバー判定
        if (player != null)
        {
            // Playerのワールド座標をビューポート座標に変換
            // ビューポート座標: カメラに映る範囲で、左下(0,0), 右上(1,1)
            Vector3 viewportPos = Camera.main.WorldToViewportPoint(player.position);

            if (viewportPos.x < gameOverMargin)
            {
                // ここにゲームオーバー処理を実装
                Debug.Log("ゲームオーバー！ Playerが画面左外に出ました。");
                // 例: Time.timeScale = 0f; または SceneManager.LoadScene("GameOverScene");
            }
        }
    }
}
