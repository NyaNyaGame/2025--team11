using UnityEngine;

public class BossAttack : MonoBehaviour
{
    // --- インスペクターで設定する項目 ---

    [Header("発射設定")]
    [Tooltip("発射する弾丸のプレハブ")]
    public GameObject bulletPrefab;

    [Tooltip("弾丸の発射間隔（秒）")]
    public float fireRate = 2.5f;

    [Header("プレイヤー参照")]
    [Tooltip("プレイヤーのトランスフォーム")]
    public Transform playerTransform; // インスペクターでプレイヤーオブジェクトをD&Dして設定

    [Tooltip("スクロール速度（ワールド単位/秒）")]
    public float scrollSpeed = 2.0f; 
    private const float STOP_SCROLL_X = 186f;

    // --- 内部変数 ---

    private float nextFireTime = 0f; // 次に発射できる時刻（Time.timeと比較）

    // --- Unity ライフサイクルメソッド ---

    void Start()
    {
        // プレイヤーのTransformが設定されていない場合の安全策
        if (playerTransform == null)
        {
            // "Player"タグのオブジェクトを探す
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                playerTransform = player.transform;
            }
            else
            {
                Debug.LogError("Playerオブジェクトが見つかりません。インスペクターで設定するか、タグを確認してください。");
            }
        }
    }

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
        // 現在時刻が次に発射できる時刻を超えたかチェック（2.5秒ごと）
        if (Time.time > nextFireTime)
        {
            // 弾丸発射処理の実行
            FireBullet();

            // 次に発射できる時刻を更新 (現在の時刻 + 発射間隔)
            // 0秒目（ゲーム開始直後）は発射しない制御も兼ねている
            nextFireTime = Time.time + fireRate;
        }
    }

    // --- 弾丸発射の具体的なロジック ---

    private void FireBullet()
    {
        if (playerTransform == null || bulletPrefab == null)
        {
            // 必要なものが設定されていない場合は処理を中断
            return;
        }

        // 1. プレイヤーのY座標を取得
        float playerY = playerTransform.position.y;

        // 2. 弾丸の目標Y座標を決定
        float bulletTargetY;
        
        // Playerのy座標が0より上かチェック
        if (playerY > 0f)
        {
            // 前者の処理: y座標 2.5
            bulletTargetY = 2.8f;
        }
        else // playerY <= 0f の場合
        {
            // 後者の処理: y座標 -1.6
            bulletTargetY = -1.3f;
        }

        // 3. 弾丸の発射位置を決定
        // X座標はボスの現在位置、Y座標は決定した目標Y座標
        Vector3 firePosition = new Vector3(transform.position.x, bulletTargetY, transform.position.z);

        // 4. 弾丸を生成（発射）
        // transform.rotation はボスの回転情報を使用
        Instantiate(bulletPrefab, firePosition, transform.rotation);
        
        Debug.Log("弾丸を発射しました。目標Y座標: " + bulletTargetY);
    }
}