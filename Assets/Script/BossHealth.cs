using UnityEngine;
using UnityEngine.SceneManagement;

public class BossHealth : MonoBehaviour
{
    [Header("体力設定")]
    [SerializeField] private int maxHealth = 100; // ボスの最大HP
    private int currentHealth;
     // 遷移先のシーン名をInspectorから設定できるようにします
    [SerializeField]
    private string nextSceneName = "Epilog"; 
    

    // プレイヤーの弾丸のタグ
    private const string PlayerBulletTag = "Bullet"; 

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log("ボスHP: " + currentHealth);
    }

    /// <summary>
    /// ダメージを受ける処理。プレイヤーの弾丸から呼び出される。
    /// </summary>
    /// <param name="damageAmount">受けるダメージ量</param>
    public void TakeDamage(int damageAmount)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damageAmount;
        Debug.Log("ボスがダメージを受けた！ 残りHP: " + currentHealth);

        // ダメージ時のエフェクト処理などをここに追加
        // 例: GetComponent<SpriteRenderer>().color = Color.gray;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    /// <summary>
    /// 衝突判定 (2D)
    /// </summary>
    private void OnTriggerEnter2D(Collider2D other)
    {
        // プレイヤーの弾丸 (タグが "Bullet") に当たったかチェック
        if (other.CompareTag(PlayerBulletTag))
        {
            // ダメージ処理を呼び出し
            // 弾丸のダメージ量を直接設定するか、固定値 (例: 10) を設定
            TakeDamage(10); 
            
            // 衝突した弾丸を破壊
            Destroy(other.gameObject); 
        }
    }

    /// <summary>
    /// ボスが倒された時の処理
    /// </summary>
    private void Die()
    {
        Debug.Log("ボスを撃破！ゲームクリア！");

        // 撃破エフェクトやドロップアイテムの生成などをここに追加

        // ボスオブジェクトを破壊
        Destroy(gameObject); 
        
        // (GameManagerなどに撃破を通知する処理を記述)
        SceneManager.LoadScene(nextSceneName);
    }
    
    // UI表示のために現在の体力を取得するプロパティ（オプション）
    public int CurrentHealth => currentHealth;
}