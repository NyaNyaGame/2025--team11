using UnityEngine;

public class Bullet : MonoBehaviour
{

    public enum BulletType { A, B, C }
    public BulletType type;
    public bool canPierceObstacles = false;
    private Collider2D bulletCollider;
    
    public void DestroyBullet()
    {
        Destroy(gameObject);
    }
    
    void Awake()
    {
        bulletCollider = GetComponent<Collider2D>();
        if (bulletCollider == null)
        {
            Debug.LogError("BulletにはCollider2Dコンポーネントが必要です。");
        }
    }

    void Start()
    {
        Destroy(gameObject, 2f); // 2秒後に自動消滅
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        BossHealth bossHealth = other.GetComponent<BossHealth>();
        if (bossHealth != null)
        {
            // ボスに与えるダメージ量を10に設定
            int damageAmount = 10;

            // ダメージ処理はBossHealth側で実行されるため、ここでは弾丸を破壊するのみ
            // NOTE: ボスへのダメージ処理はBossHealth.OnTriggerEnter2Dに任せるのが一般的ですが、
            // 弾丸側からも呼び出す場合は、弾丸の破壊はここで行います。
            
            // bossHealth.TakeDamage(damageAmount); // (もし弾丸側からダメージを与えるならこれを使用)

            Destroy(gameObject); // 弾も消える
            return; // 処理を終了
        }
        
        // 敵や壁に当たったときの処理（例）
        if (other.CompareTag("Enemy"))
        {
            // 衝突した敵が画面内にいる場合のみ破壊
            if (IsTargetInViewport(other.transform)) 
            {
                Destroy(other.gameObject); // 敵を消す
                Debug.Log("敵が死んだ");
            }
            
            // 敵が画面内/外に関わらず、弾丸自体は衝突したため破棄する
            Destroy(gameObject);       // 弾も消える
        }
        
        if (other.CompareTag("Obstacle"))
        {
            // 障害物を破壊
            Destroy(other.gameObject);

            // B弾とC弾は貫通するので、弾丸自体は破壊しない
            if (!canPierceObstacles)
            {
                Destroy(gameObject); // A弾は障害物と衝突したら自身も破壊
            }
        }
    }
    
    // ... (OnBecameInvisible, OnBecameVisible は変更なし)

    /// <summary>
    /// 画面外に出たときの処理：当たり判定を無効化
    /// </summary>
    private void OnBecameInvisible()
    {
        if (bulletCollider != null)
        {
            bulletCollider.enabled = false; 
        }
    }

    /// <summary>
    /// 画面内に戻ってきたときの処理：当たり判定を再有効化
    /// </summary>
    private void OnBecameVisible()
    {
        if (bulletCollider != null)
        {
            bulletCollider.enabled = true;
        }
    }
    
    /// <summary>
    /// ターゲットがカメラのビューポート内（+マージン）にいるかどうかを確認します
    /// </summary>
    private bool IsTargetInViewport(Transform target)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return true;

        Vector3 viewportPoint = mainCamera.WorldToViewportPoint(target.position);
        float margin = 0.1f; 

        bool inViewport = viewportPoint.x > -margin &&
                          viewportPoint.x < 1f + margin &&
                          viewportPoint.y > -margin &&
                          viewportPoint.y < 1f + margin &&
                          viewportPoint.z > 0;

        return inViewport;
    }
}