using UnityEngine;
using System.Linq; // ホーミング弾のターゲット選択に使用
using System.Collections.Generic; // Listを使用
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // ... (既存のHeaderと変数は省略)

    [Header("サウンド設定")]
    [SerializeField] private AudioClip shootSound; // 弾丸発射音のSE
    [SerializeField] private AudioClip hitSound;   // プレイヤー被弾音のSE

    // ... (既存の変数、const値は省略)

    private AudioSource audioSource; // 追加: AudioSourceコンポーネント
    [Header("移動設定")]
    public float moveSpeed = 5f;

    [Header("射撃基本設定")]
    public Transform firePoint;
    public float bulletSpeed = 10f;
    public float fireRate = 0.2f;
    
    [Header("弾丸プレハブ")]
    [Tooltip("標準弾 (A, C用)")]
    public GameObject bulletPrefab;
    [Tooltip("直径1.5倍弾 (B用)")]
    public GameObject largeBulletPrefab;
    [Tooltip("ホーミング弾 (C用)")]
    public GameObject homingBulletPrefab;

    private Vector2 moveInput;
    private Vector2 lastMoveDir = Vector2.up; // 最初の向きは上
    private float fireCooldown = 0f;
    private Rigidbody2D rb;
    private Animator animator;

    // カメラ位置による射撃分岐判定値
    private const float SHOOT_A_MAX_X = 0.33f;
    private const float SHOOT_B_MIN_X = 0.33f;
    private const float SHOOT_B_MAX_X = 0.67f;
    private const float HOMING_MAX_TARGETS = 3;             

    private const float BOUNDARY_MARGIN_Y = 0.05f;
    private const float BOUNDARY_MARGIN_X = 0.05f; // 左右のマージン (プレイヤーがはみ出さないように)
   // **追加: シーン遷移のターゲットX座標**
   private const float NEXT_SCENE_TRIGGER_X = 211f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>(); // 追加: AudioSourceを取得
        // ゲーム開始時に最大体力に設定
        if (firePoint == null)
        {
            Debug.LogError("Fire Pointが設定されていません。PlayerのTransformの子に設定してください。");
        }
        // AudioSourceのチェック
        if (audioSource == null)
        {
            Debug.LogError("PlayerControllerにAudioSourceコンポーネントが見つかりません！");
        }

        // TODO(sunshine)がここから記述
        moveInput = Vector2.up;
        // ここまで

        // TODO(sunshine)がここから記述
        // ここまで
        

    }

    void Update()
    {
        // TODO(sunshine)がここから記述
        Vector2 lastMoveInput = moveInput;
        // ここまで
        
        // --- 移動入力 ---
        moveInput = Vector2.zero;
        
        if (Input.GetKey(KeyCode.W)) moveInput = Vector2.up;
        else if (Input.GetKey(KeyCode.S)) moveInput = Vector2.down;
        else if (Input.GetKey(KeyCode.A)) moveInput = Vector2.left;
        else if (Input.GetKey(KeyCode.D)) moveInput = Vector2.right;
        
        // TODO(sunshine)がここから記述
        bool isInputValueChanged = moveInput != lastMoveInput;
        // ここまで

        if (moveInput != Vector2.zero)
        {
            lastMoveDir = moveInput; // 最後に押した方向を記録
        }
        
        // TODO(sunshine)がここから記述
        // if (isInputValueChanged)
        // {
        //     animator.SetFloat("value_x", moveInput.x);
        //     animator.SetFloat("value_y", moveInput.y);
        // }
        
        animator.SetFloat("value_x", lastMoveDir.x);
        animator.SetFloat("value_y", lastMoveDir.y);
        animator.SetBool("isMove", moveInput != Vector2.zero);
        // ここまで

        // --- 移動処理 ---
        rb.linearVelocity = moveInput * moveSpeed;
        ClampPlayerPosition();

        // --- アニメーション制御 ---
        bool isMoving = moveInput != Vector2.zero;

        if (animator != null)
        {

            animator.SetBool("IsMoving", isMoving);
            animator.SetFloat("MoveX", lastMoveDir.x);
            animator.SetFloat("MoveY", lastMoveDir.y);

            // TODO(sunshine)がここから記述
            // if (!isMoving)
            // {
            //     animator.speed = 0f;
            // }
            // else
            // {
            //     animator.speed = 1f;
            // }
            
            // ここまで
        }

        // --- firePoint の位置と向きの調整 ---
        if (firePoint != null)
        {
            firePoint.localPosition = lastMoveDir * 0.5f;
            float angle = Mathf.Atan2(lastMoveDir.y, lastMoveDir.x) * Mathf.Rad2Deg;
            firePoint.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        // --- 射撃処理 ---
        fireCooldown -= Time.deltaTime;

        if (Input.GetKey(KeyCode.Space) && fireCooldown <= 0f)
        {
            HandleShooting();
            fireCooldown = fireRate;
        }

        // --- カメラ左側からのゲームオーバー判定 ---
        CheckGameOver();
        // **追加: 次のシーンへの遷移判定**
        CheckNextScene();





        // firePointの位置をlastMoveDirに応じて調整
        //firePoint.localPosition = lastMoveDir * 0.5f; // 0.5fはプレイヤーの中心からの距離（調整が必要）


    }

    // --- 射撃処理の振り分け ---
    private void HandleShooting()
    {
        // Playerのワールド座標をビューポート座標に変換
        // ビューポート座標: 左下(0,0), 右上(1,1)
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
        float playerScreenX = viewportPos.x;

        if (playerScreenX <= SHOOT_A_MAX_X)
        {
            // 画面左から40%以内 -> 射撃A (62〜70行目相当)
            ShootA();
        }
        else if (playerScreenX >= SHOOT_B_MIN_X && playerScreenX <= SHOOT_B_MAX_X)
        {
            // 50%〜60%の間 -> 射撃B (直径1.5倍弾)
            ShootB();
        }
        else if (playerScreenX > SHOOT_B_MAX_X)
        {
            // 60%以上 -> 射撃C (3弾ホーミング弾)
            ShootC();
        }
        // 40%〜50%の間は何も発射しない
    }
    // Aの処理: 標準弾 (62〜70行目の処理に相当)
    private void ShootA()
    {
        PerformShot(bulletPrefab);
        PlayShootSound(); // 追加: 発射音を再生
        Debug.Log("射撃A: 標準弾を発射");
    }

    // Bの処理: 直径1.5倍の弾丸
    private void ShootB()
    {
        PerformShot(largeBulletPrefab);
        PlayShootSound(); // 追加: 発射音を再生
        Debug.Log("射撃B: 拡大弾を発射");
    }

    // Cの処理: 3弾のホーミング弾（画面内の敵を重複なしに狙う）
    private void ShootC()
    {
        PlayShootSound(); // 追加: 発射音を再生
        // 1. 画面内に存在する敵をすべて取得し、画面内の敵のみに絞り込む
        GameObject[] allEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        List<Transform> enemiesOnScreen = new List<Transform>();

        foreach (GameObject enemy in allEnemies)
        {
            Vector3 viewportPos = Camera.main.WorldToViewportPoint(enemy.transform.position);

            // 画面内（X: 0〜1, Y: 0〜1, Z: カメラの手前）をチェック
            if (viewportPos.x >= 0 && viewportPos.x <= 1 &&
                viewportPos.y >= 0 && viewportPos.y <= 1 &&
                viewportPos.z > 0)
            {
                enemiesOnScreen.Add(enemy.transform);
            }
        }

        // 2. ターゲットの数を決定（最大3体、敵の数以下）
        int maxHomingCount = Mathf.Min((int)HOMING_MAX_TARGETS, enemiesOnScreen.Count);
        int straightCount = (int)HOMING_MAX_TARGETS - maxHomingCount; // 直進弾の数
        var targets = enemiesOnScreen.OrderBy(x => Random.value).Take(maxHomingCount).ToList();
        // 4. ホーミング弾を発射 (敵の数だけ、最大3弾)
        for (int i = 0; i < maxHomingCount; i++)
        {
            // lastMoveDir（方向ベクトル）から回転角度を計算 (初期発射方向)
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, lastMoveDir);
            
            // ホーミング弾を生成
            GameObject homing = Instantiate(homingBulletPrefab, firePoint.position, rotation);
            
            // HomingBulletスクリプトを取得し、ターゲットと速度を設定
            HomingBullet homingScript = homing.GetComponent<HomingBullet>();
            if (homingScript != null)
            {
                // ホーミング処理を開始
                homingScript.Initialize(targets[i], bulletSpeed);
            }
            // HomingBulletスクリプトがない場合でも、初速は設定しておく
            Rigidbody2D rb = homing.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.linearVelocity = lastMoveDir * bulletSpeed;
            }
            
            Debug.Log($"射撃C: ホーミング弾 {i + 1} 弾目を発射 (ターゲット: {targets[i].name})");
        }

        // 5. 残りの直進弾を発射（団子状の表現）
        for (int i = 0; i < straightCount; i++)
        {
            // 団子状に見せるために、進行方向 (lastMoveDir) に沿って弾をわずかにずらして発射
            // オフセット量（0.2fは調整値。弾の見た目に応じて調整してください）
            Vector3 offset = lastMoveDir * (2.0f * (i + 1)); 

            // lastMoveDir（方向ベクトル）から回転角度を計算
            Quaternion rotation = Quaternion.FromToRotation(Vector3.up, lastMoveDir);

            // 標準弾のプレハブを使用
            GameObject straight = Instantiate(homingBulletPrefab, firePoint.position + offset, rotation);

            Rigidbody2D rbStraight = straight.GetComponent<Rigidbody2D>();
            if (rbStraight != null)
            {
                // 速度を設定
                rbStraight.linearVelocity = lastMoveDir * bulletSpeed;
            }
            Debug.Log($"射撃C: 直進弾 {i + 1} 弾目を発射 (団子状)");
        }
        
        if (maxHomingCount + straightCount == 0)
        {
            Debug.Log("射撃C: 画面内に敵がいない、または発射数が0のため、弾は発射されませんでした。");
        }
            
        /*if (maxHomingCount > 0)
        {
            

            
            for (int i = 0; i < targets.Count; i++)
            {
                GameObject homing = Instantiate(homingBulletPrefab, firePoint.position, firePoint.rotation);

                // ホーミング弾スクリプト（例: HomingBullet.cs）にターゲットを設定する処理を呼び出す
                // homing.GetComponent<HomingBullet>().SetTarget(targets[i]);
                Debug.Log($"射撃C: ホーミング弾 {i + 1} 弾目を発射 (ターゲット: {targets[i].name})");
            }
        }
        else
        {
            Debug.Log("射撃C: 画面内に敵がいないため、ホーミング弾は発射しませんでした。");
        }*/
    }
    // A/Bで使用する共通の弾丸発射ロジック
    private void PerformShot(GameObject bulletToInstantiate)
    {
        if (firePoint == null || bulletToInstantiate == null) return;

        // lastMoveDir（方向ベクトル）から回転角度を計算
        Quaternion rotation = Quaternion.FromToRotation(Vector3.up, lastMoveDir);

        // 弾を生成（位置は firePoint、回転は向きに合わせる）
        GameObject bullet = Instantiate(bulletToInstantiate, firePoint.position, rotation);

        // 弾のRigidbodyを進行方向に飛ばす
        Rigidbody2D rbBullet = bullet.GetComponent<Rigidbody2D>();
        if (rbBullet != null)
        {
            // B弾も同じ速度で発射
            rbBullet.linearVelocity = lastMoveDir * bulletSpeed;
        }
    }
    // 新規追加: 発射音を再生する共通メソッド
    private void PlayShootSound()
    {
        if (audioSource != null && shootSound != null)
        {
            // PlayOneShotを使用すると、現在のAudioSourceで複数の音を同時に鳴らせる
            audioSource.PlayOneShot(shootSound);
        }
    }
    // 新規追加: 被弾音を再生するメソッド
    private void PlayHitSound()
    {
        if (audioSource != null && hitSound != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }

    // カメラ左側からのゲームオーバー判定
    private void CheckGameOver()
    {
        // Playerのワールド座標をビューポート座標に変換
        Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);

        // カメラの外に出るマージンはCameraControllerと揃える（今回は-0.1fを想定）
        const float gameOverMargin = -0.1f;

        if (viewportPos.x < gameOverMargin)
        {
            // ここにゲームオーバー処理を実装
            Debug.Log("ゲームオーバー！ Playerが画面左外に出ました。");
            Time.timeScale = 0f; // ゲームを一時停止
            // または SceneManager.LoadScene("GameOverScene"); など
        }
    }

    private void ClampPlayerPosition()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        // Playerの現在のワールド座標をビューポート座標に変換
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        // ビューポート座標のY軸を制限
        // 0 + マージン (下端) から 1 - マージン (上端) の範囲にクランプ
        viewPos.y = Mathf.Clamp(viewPos.y, 0f + BOUNDARY_MARGIN_Y, 1f - BOUNDARY_MARGIN_Y);
        // **追加:** ビューポート座標のX軸を制限
        // 0 + マージン (左端) から 1 - マージン (右端) の範囲にクランプ
        viewPos.x = Mathf.Clamp(viewPos.x, 0f + BOUNDARY_MARGIN_X, 1f - BOUNDARY_MARGIN_X);

        // 制限したビューポート座標をワールド座標に戻してPlayerに適用
        transform.position = cam.ViewportToWorldPoint(viewPos);
    }
    
    // **追加: 次のシーンへの遷移判定処理**
    private void CheckNextScene()
    {
        if (transform.position.x >= NEXT_SCENE_TRIGGER_X)
        {
            Debug.Log($"PlayerがX座標 {NEXT_SCENE_TRIGGER_X} に到達しました。次のシーンへ遷移します。");
            GoToNextScene();
        }
    }

    /// <summary>
    /// 次のシーンに遷移する処理
    /// </summary>
    private void GoToNextScene()
    {
        
      // 次のシーンをロード
        SceneManager.LoadScene("Interval");
       
    }

    
    /// <summary>
    /// ダメージを受ける処理。敵の弾丸などから呼び出される。
    /// </summary>
    /// <param name="damageAmount">受けるダメージ量</param>
}


