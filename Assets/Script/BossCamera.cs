using UnityEngine;

public class BossCamera : MonoBehaviour
{
    [Header("カメラ設定")]
    
    [Header("ゲームオーバー判定")]
    [Tooltip("Playerオブジェクトをここにドラッグ")]
    public Transform player; 
    [Tooltip("画面左端からGame Overとなるマージン（ビューポート座標: 0.0〜1.0）")]
    public float gameOverMargin = -0.1f; // 画面左端（0.0）より少し外に出たら

    // Update is called once per frame
    void Update()
    {
        
        // 2. Playerが画面左側の外に出た場合のゲームオーバー判定
        if (player != null)
        {
            // Playerのワールド座標をビューポート座標に変換
            // ビューポート座標: カメラに映る範囲で、左下(0,0), 右上(1,1)
            Vector3 viewportPos = Camera.main.WorldToViewportPoint(player.position);

           
        }
    }
}
