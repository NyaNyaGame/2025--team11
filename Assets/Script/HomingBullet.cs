using UnityEngine;

public class HomingBullet : MonoBehaviour
{
    private Transform target;
    private Rigidbody2D rb;
    private float speed;

    // 追尾回転速度 (Inspectorで調整可能)
    [SerializeField]
    [Tooltip("一秒間に何度まで方向転換できるか")]
    private float rotateSpeed = 300f;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            Debug.LogError("HomingBulletにはRigidbody2Dコンポーネントが必要です。");
            enabled = false;
        }
    }

    /// <summary>
    /// ホーミング弾を初期化し、ターゲットと速度を設定します。
    /// </summary>
    /// <param name="initialTarget">追尾するターゲットのTransform</param>
    /// <param name="bulletSpeed">弾丸の速度</param>
    public void Initialize(Transform initialTarget, float bulletSpeed)
    {
        target = initialTarget;
        speed = bulletSpeed;
    }

    // 物理演算はFixedUpdateで処理します
    void FixedUpdate()
    {
        // 【重要：追尾条件に画面内チェックを追加】
        // ターゲットが存在し、アクティブで、かつ画面内にいる場合に追尾処理を行う
        if (target != null && target.gameObject.activeInHierarchy && IsTargetInViewport(target))
        {
            // ターゲット方向へのベクトルを計算
            Vector2 directionToTarget = (Vector2)target.position - rb.position;
            directionToTarget.Normalize();

            // 現在の進行方向（線形速度の向き）
            Vector2 currentDirection = rb.linearVelocity.normalized;

            // ターゲット方向への回転量を計算
            float angleChange = Vector2.SignedAngle(currentDirection, directionToTarget);

            // 追尾回転速度でクランプし、回転量を決定
            float rotationAmount = Mathf.Clamp(angleChange,
                                               -rotateSpeed * Time.fixedDeltaTime,
                                               rotateSpeed * Time.fixedDeltaTime);

            // Z軸を中心に回転させて新しい進行方向を計算
            Quaternion rotation = Quaternion.AngleAxis(rotationAmount, Vector3.forward);
            Vector2 newDirection = rotation * currentDirection;

            // 新しい方向へ速度を設定して追尾
            rb.linearVelocity = newDirection * speed;
        }
        else if (rb.linearVelocity.magnitude < 0.1f)
        {
            // ターゲットを失い、かつ停止してしまった場合は...
        }
    }
    
    private void OnTriggerEnter2D(Collider2D other)
{
    // 敵 (Tagが "Enemy") に衝突した場合のみ
    if (other.CompareTag("Enemy"))
    {
        // 【重要：衝突した敵が画面内にいるかチェックを追加】
        // 敵が画面内にいる場合のみ、ダメージ処理と敵の破壊を実行する
        if (IsTargetInViewport(other.transform)) 
        {
            // 敵へのダメージ処理などをここに追加
            // 例: other.GetComponent<EnemyScript>().TakeDamage(1); 
            Destroy(other.gameObject); // 敵を消す
            
            // 弾丸自身を破棄する
            Destroy(this.gameObject);
        }
        else
        {
            // 敵が画面外にいる場合は、敵は破壊しないが、
            // 弾丸は敵に衝突したので、弾丸自身は破棄する（貫通しない場合）
            Destroy(this.gameObject);
            
            // NOTE: ここで弾丸を破棄しないと、画面外の敵に何度も衝突し続ける可能性があります。
        }
    }
}

    // 画面外に出た場合の処理や、敵との衝突処理などをここに追加
    private void OnBecameInvisible()
    {
        Destroy(this.gameObject);
    }
    
    /// <summary>
    /// ターゲットがカメラのビューポート内（+マージン）にいるかどうかを確認します
    /// </summary>
    private bool IsTargetInViewport(Transform target)
    {
        // カメラを取得（メインカメラを想定）
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return true; // カメラがない場合は追尾を許可 (デバッグ用)

        // ワールド座標をビューポート座標に変換
        // ビューポート座標は (0, 0) (左下) から (1, 1) (右上) の範囲
        Vector3 viewportPoint = mainCamera.WorldToViewportPoint(target.position);

        // 画面の少し外側も許容範囲とするために、範囲を少し広げる
        float margin = 0.1f; 

        // ターゲットがビューポート内 (+マージン) にあるかチェック
        bool inViewport = viewportPoint.x > -margin &&
                          viewportPoint.x < 1f + margin &&
                          viewportPoint.y > -margin &&
                          viewportPoint.y < 1f + margin &&
                          viewportPoint.z > 0; // カメラの前面にあること

        return inViewport;
    }
}