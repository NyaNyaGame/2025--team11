using UnityEngine;

public class PlayerShoot4Dir : MonoBehaviour
{
    public GameObject bulletPrefab;   // 発射するPrefab
    public float bulletSpeed = 10f;
    public float fireRate = 0.25f;
    public Transform firePoint;    

    // 上下左右どの方向を向いているか
    private Vector2 lastDir = Vector2.down; // 初期は下向き
     private float fireTimer = 0f;

    void Update()
    {
      fireTimer -= Time.deltaTime;;
        

         fireTimer -= Time.deltaTime; 

        // スペースキーで発射
        if (Input.GetKeyDown(KeyCode.Space) )
        {
            if (fireTimer <= 0f)
            {
                Shoot();
                fireTimer = fireRate;
            }
        }
    }

    void Shoot()
    {
        // プレイヤー位置に生成
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Rigidbody2D で飛ばす
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = firePoint.up * bulletSpeed;
        }

        // 向きに応じて見た目も回転させたい場合
        /*float angle = 0f;
        if (lastDir == Vector2.up) angle = 90f;
        else if (lastDir == Vector2.down) angle = -90f;
        else if (lastDir == Vector2.left) angle = 180f;
        else if (lastDir == Vector2.right) angle = 0f;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);*/
    }
}

