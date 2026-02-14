using UnityEngine;

public class BulletController : MonoBehaviour
{
    [SerializeField] float bulletSpeed = 10f; // 弾の移動速度
    [SerializeField] float lifetime = 3f; // 弾の寿命（画面外に出たときなどの保険）
    
    private Vector3 direction; // 発射方向

    void Start()
    {
        // 弾を一定時間後に自動で消滅させる
        Destroy(gameObject, lifetime);
    }

    // 敵スクリプトから呼び出され、発射方向を設定
    public void SetDirection(Vector3 dir)
    {
        direction = dir;
    }

    void Update()
    {
        // 設定された方向に移動
        transform.Translate(direction * bulletSpeed * Time.deltaTime, Space.World);
    }

    // 衝突判定（Collider/Rigidbodyが必須）
    void OnTriggerEnter2D(Collider2D other)
    {
        // **プレイヤーに接触した場合の処理**
        if (other.CompareTag("Player"))
        {
            // プレイヤーのダメージ処理コンポーネントを取得
            // ※ここではPlayerHealthというコンポーネントがプレイヤーにあると仮定
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            
            if (playerHealth != null)
            {
                // 1ダメージを与える
                playerHealth.TakeDamage(1); 
            }

            // 弾丸を消す
            Destroy(gameObject);
        }
        
        // それ以外のオブジェクト（壁など）に当たった時の処理もここに追加...
    }
}