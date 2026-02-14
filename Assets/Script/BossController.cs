using UnityEngine;

public class BossController : MonoBehaviour
{
    // ボスの状態を定義する列挙型 (Enum)
    public enum BossState
    {
        Idle,            // 待機/クールダウン
        Phase1_Attack,   // 基本攻撃（シンプルな弾）
        Phase2_Special,  // 特殊攻撃（弾幕やレーザー）
        Chase            // 移動・追尾
    }

    [Header("現在の状態")]
    public BossState currentState = BossState.Idle;

    [Header("ターゲット")]
    private Transform player;

    [Header("移動・HP設定")]
    [SerializeField] float moveSpeed = 4f;
    [SerializeField] float transitionTime = 2f; // 状態遷移のクールダウン時間
    private float stateTimer;                   // 状態の切り替えを計るタイマー

    [SerializeField] GameObject bulletPrefab; // 弾丸のプレハブ
    [SerializeField] Transform muzzle; // 弾丸を生成する位置（銃口）
    [SerializeField] float fireRate = 1.0f; // 発射間隔（秒）
    private float nextFireTime = 0f; // 次に弾を発射できる時刻
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // プレイヤーのTransformを取得
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null) player = playerObject.transform;
        
        // 最初の状態を設定
        stateTimer = transitionTime;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        // 状態を切り替えるメインロジック
        HandleStateSwitching();

        // 現在の状態に基づいて行動を実行
        switch (currentState)
        {
            case BossState.Idle:
                IdleBehavior();
                break;
            case BossState.Phase1_Attack:
                AttackPhase1();
                break;
            case BossState.Phase2_Special:
                AttackPhase2();
                break;
            case BossState.Chase:
                ChaseBehavior();
                break;
        }

    }
    void HandleStateSwitching()
    {
        stateTimer -= Time.deltaTime;

        if (stateTimer <= 0f)
        {
            // HPが減ったら強制的に特殊攻撃に遷移するなどのロジックも追加可能 (例: BossHealth.CurrentHP < MaxHP * 0.5f)

            // 次の状態をランダムに決定
            int nextStateIndex = Random.Range(1, 4); // Idle (0) はスキップし、1, 2, 3 の状態を選択

            // 決定した状態に遷移
            currentState = (BossState)nextStateIndex;

            // 遷移が完了したら、タイマーをリセット (次の状態の継続時間やクールダウン時間として再利用)
            stateTimer = transitionTime;

            Debug.Log("ボス状態遷移: " + currentState.ToString());
        }
    }
    void IdleBehavior()
    {
        // 待機中は動かないか、非常にゆっくり動く
        // transform.Translate(Vector3.zero);
        // ここではタイマーが切れるのを待つだけ
    }
    void AttackPhase1()
    {
        // プレイヤーの方向を向いて攻撃（EnemyControllerのChasePlayerとShootBulletを再利用）

        // 追尾（ゆっくり追うか、その場に留まる）
        ChasePlayer(moveSpeed / 2f); // 半分の速度でゆっくり追尾

        // 攻撃処理（シンプルな自機狙い弾）
        HandleShooting(); // 0.5秒間隔で発射 (この関数は別途作成が必要)
    }
    void AttackPhase2()
    {
        // 追尾は行わない（ボスを特定の位置に固定したい場合）

        // 攻撃処理（広範囲または弾幕パターン）
        HandleShooting(); // 0.1秒間隔で高速連射

        // ※ 弾丸の生成ロジック自体を、扇状に広がるように ShootBulletSpecial() などに分ける必要があります
    }
    void ChaseBehavior()
    {
        // プレイヤーへ全力で追尾
        ChasePlayer(moveSpeed);

        // 追尾中は攻撃を止めるか、非常にゆっくりとした攻撃頻度にする
        // HandleShooting(5f); // 5秒に1回など
    }

    // ------------------------------------------
    // 共通関数 (EnemyControllerから流用)
    // ------------------------------------------

    void ChasePlayer(float speed)
    {
        Vector3 direction = (player.position - transform.position).normalized;
        transform.Translate(direction * speed * Time.deltaTime, Space.World);
    }
    void HandleShooting()
    {
        // 現在の時間が、次に発射できる時刻（nextFireTime）を超えているかチェック
        if (Time.time >= nextFireTime)
        {
            ShootBullet();
            // 次に発射できる時刻を更新 (現在の時刻 + 発射間隔)
            nextFireTime = Time.time + fireRate;
        }
    }
    void ShootBullet()
    {
        // 弾丸を生成
        GameObject bullet = Instantiate(bulletPrefab, muzzle.position, Quaternion.identity);

        // 弾丸のRigidbodyを取得し、プレイヤーの方向へ力を加える、または直接速度を設定する
        // ※この例では、弾丸自身のスクリプトで速度制御することを推奨しますが、ここでは発射方向だけ設定
        Vector3 shootDirection = (player.position - muzzle.position).normalized;

        // 弾丸スクリプトに発射方向を渡すなどの処理を BulletController.cs で行う
        BulletController bulletController = bullet.GetComponent<BulletController>();
        if (bulletController != null)
        {
            bulletController.SetDirection(shootDirection);
        }
    }

}
