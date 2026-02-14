using UnityEngine;

public class BossBullet : MonoBehaviour
{
    [Tooltip("弾丸の移動速度 (ワールド単位/秒)")]
    public float speed = 10f; // 適切な速度を設定してください

    [Tooltip("弾丸が消滅するまでの時間")]
    public float lifetime = 3f; // 画面外に出るなど、適切な時間で消す

    void Start()
    {
        // 指定した時間後に自動的にこのオブジェクトを破壊する
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        
        transform.Translate(Vector2.left * speed * Time.deltaTime);

        // ※ 補足:
        // シューティングゲームの多くは2D/2.5Dで、X軸が横、Y軸が縦なので、
        // 弾丸の向きを「右」（Vector3.right）や「左」（Vector3.left）にしたい場合は
        // transform.Translate(Vector3.right * speed * Time.deltaTime);
        // のように変更する必要があります。
        
        // 生成時に回転を設定していない場合、transform.forwardはワールド座標のZ軸なので注意。
    }
}
