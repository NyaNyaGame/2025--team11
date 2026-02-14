using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class PlayerHealth : MonoBehaviour
{
    [Header("UI設定")] // 👈 追加
    [SerializeField] private Image healthBarImage; // 👈 追加: HPゲージのImageコンポーネント
    [Header("体力設定")]
    [SerializeField] private int maxHealth = 20; // 最大体力
    private int currentHealth;                  // 現在の体力
                                                // 追加: 自身のBoxCollider2Dを取得するための変数
    private BoxCollider2D boxCollider;

    // 敵の弾丸のタグを定数として定義しておくと便利
    private const string EnemyBulletTag = "EnemyBullet";
    // 遷移先のシーン名をInspectorから設定できるようにします
    [SerializeField]
    private string nextSceneName = "GameOver"; 
    
    



    void Start()
    {
        // 1. BoxCollider2Dを取得する処理を追加
        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider == null)
        {
            Debug.LogError("PlayerHealth: BoxCollider2Dがアタッチされていません！");
        }


        // ゲーム開始時に最大体力に設定
        currentHealth = maxHealth;
        

        // 👈 追加: ゲーム開始時にもゲージを更新し、満タンの状態にする
        UpdateHealthBar();
        Debug.Log("プレイヤーHP: " + currentHealth);
        
    }
    private void UpdateHealthBar() // 👈 追加
    {
        if (healthBarImage != null)
        {
            // (現在の体力 / 最大体力) の割合を計算して fillAmount に設定
            healthBarImage.fillAmount = (float)currentHealth / maxHealth; 
        }
    }

    /// <summary>
    /// ダメージを受ける処理。敵の弾丸などから呼び出される。
    /// </summary>
    /// <param name="damageAmount">受けるダメージ量</param>
    public void TakeDamage(int damageAmount)
    {
        if (currentHealth <= 0) return; // すでに死亡している場合は処理しない

        // 体力からダメージ分を減らす
        currentHealth -= damageAmount;
        Debug.Log("ダメージを受けた！ 現在のHP: " + currentHealth);
        UpdateHealthBar();
        // 体力が0以下になったら死亡処理を呼び出す
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            // ダメージエフェクトや無敵時間の処理などをここに追加
            // 例: GetComponent<SpriteRenderer>().color = Color.red; (一瞬赤くする)
        }
    }

    /// <summary>
    /// 体力が0になった時の処理（ゲームオーバー処理など）
    /// </summary>
    private void Die()
    {
        Debug.Log("プレイヤーは倒されました！ ゲームオーバー");

        // プレイヤーオブジェクトを非アクティブにするか、破壊する
        gameObject.SetActive(false);
        // 設定した名前のシーンに遷移します
        SceneManager.LoadScene(nextSceneName);

        // (GameObject.Destroy(gameObject);)

        // ゲームマネージャーなどにゲームオーバーを通知する処理を記述
        // 例: FindObjectOfType<GameManager>().GameOver();
    }

    // UI表示のために現在の体力を取得するプロパティ（オプション）
    public int CurrentHealth => currentHealth;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 衝突した相手のタグが「EnemyBullet」か確認
        if (other.CompareTag(EnemyBulletTag))
        {
            // 敵の弾丸であるため、1ダメージを受ける
            TakeDamage(1);

            // 衝突した弾丸を破壊（消去）する
            Destroy(other.gameObject); 
        }
    }
    



}