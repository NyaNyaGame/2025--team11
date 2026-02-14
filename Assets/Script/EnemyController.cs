using UnityEngine;

public class EnemyController : MonoBehaviour
{
    // === Inspectorから設定する変数（設定パネルで調整可能） ===
    [Header("移動設定")]
    [SerializeField] float moveSpeed = 3f; // 敵の移動速度
    [SerializeField] float chaseRange = 10f; // 追跡を開始する距離（追加）
    
    [Header("攻撃設定")]
    [SerializeField] GameObject bulletPrefab; // 弾丸のプレハブ
    [SerializeField] Transform muzzle; // 弾丸を生成する位置（銃口）
    [SerializeField] float fireRate = 1.0f; // 発射間隔（秒）
    [SerializeField] LayerMask obstructionMask; // 障害物となるレイヤー（追加）


    // === 内部で使用する変数 ===
    private Transform player; // プレイヤーのTransformコンポーネント
    private float nextFireTime = 0f; // 次に弾を発射できる時刻
    private bool isPlayerVisible = false; // プレイヤーが見えているか（追加）
    [Header("サウンド設定")]
    [SerializeField] private AudioClip destroySound; // 敵の消滅音のSE
    private AudioSource audioSource; // 追加: AudioSourceコンポーネント



    
    // プレイヤーオブジェクトにタグを設定していることが前提（例: "Player"）
    void Start()
    {
        // シーン内の"Player"タグがついたオブジェクトを探し、Transformを取得
        GameObject playerObject = GameObject.FindWithTag("Player");
        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogError("Playerタグの付いたオブジェクトが見つかりません！");
        }
       
    }

    void Update()
    {
        if (player == null) return; // プレイヤーが見つからなければ処理を中断

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        if (distanceToPlayer < chaseRange)
        {
            // 2. プレイヤーが障害物に隠れていないか（レイキャストチェック）
            CheckPlayerVisibility();

            if (isPlayerVisible)
            {
                // 追跡と攻撃の実行
                ChasePlayer();
                HandleShooting();
            }
        }
    }

// ------------------追尾ロジック------------------------

   

    void ChasePlayer()
    {
        // プレイヤーの方向を計算
        Vector3 direction = (player.position - transform.position).normalized;
        
        // プレイヤーの方向を向く（オプション）
        // transform.LookAt(player.position);
        
        // 敵をプレイヤーの方向へ移動
        transform.Translate(direction * moveSpeed * Time.deltaTime, Space.World);
    }
    
// ---------------------弾丸発射---------------------

   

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
    // プレイヤーの視界チェック（レイキャスト使用）
    void CheckPlayerVisibility()
    {
        Vector3 directionToPlayer = (player.position - muzzle.position).normalized;
        float distanceToPlayer = Vector3.Distance(muzzle.position, player.position);

        // 銃口からプレイヤーへ向けてレイキャストを飛ばす
        RaycastHit hit;
        if (Physics.Raycast(muzzle.position, directionToPlayer, out hit, distanceToPlayer, obstructionMask))
        {
            // レイがプレイヤーに届く前に障害物に衝突した場合、プレイヤーは見えない
            isPlayerVisible = false;
            // デバッグ表示（オプション）
            // Debug.DrawRay(muzzle.position, directionToPlayer * distanceToPlayer, Color.red);
        }
        else
        {
            // レイが何も衝突しなかった場合（またはプレイヤーに直接当たった場合）、プレイヤーは見えている
            isPlayerVisible = true;
            // デバッグ表示（オプション）
            // Debug.DrawRay(muzzle.position, directionToPlayer * distanceToPlayer, Color.green);
        }
    }
    public void Die() 
    {
        PlayDestroySound();
        
        // 敵のGameObject自体をすぐに破壊せず、音を鳴らしてから破壊を遅延させる場合は
        // ここでDestroy(gameObject)の代わりにコルーチンなどを使用する
        // ただし、この例ではすぐに音を鳴らして破壊する

        Destroy(gameObject); // 敵を破壊
    }
    
    // 新規追加: 消滅音を再生するメソッド
    private void PlayDestroySound()
    {
        if (audioSource != null && destroySound != null)
        {
            AudioSource.PlayClipAtPoint(destroySound, transform.position);
            // **重要**: 敵のGameObjectがすぐに`Destroy(gameObject)`で削除されると、
            // そのフレームで`AudioSource`も消えてしまい音が途切れる可能性があります。
            // 確実な再生のためには、音を鳴らすためだけの**一時的なGameObject**を生成して再生させる方法が推奨されます。
            // 
            // 例: AudioSource.PlayClipAtPoint(destroySound, transform.position);
            // 上記コードを使用すれば、AudioSourceコンポーネントなしで、ワールド座標でSEを再生できます。
            // その場合は、`audioSource`と`Start()`の`GetComponent`は不要になります。
        }
    }
}