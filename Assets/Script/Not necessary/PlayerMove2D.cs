using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMove2D : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;

    private int lastAxis = -1; // -1 = none, 0 = horizontal, 1 = vertical

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 入力を取得（Rawで即時反応）
        float x = Input.GetAxisRaw("Horizontal"); // -1,0,1
        float y = Input.GetAxisRaw("Vertical");

        // どのキーを最後に押したか記録
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D))
        {
            lastAxis = 0;
        }
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S))
        {
            lastAxis = 1;
        }

        // 両方押されているなら、最後に押した方向だけ残す
        if (Mathf.Abs(x) > 0.01f && Mathf.Abs(y) > 0.01f)
        {
            if (lastAxis == 0) y = 0;
            else if (lastAxis == 1) x = 0;
            else y = 0; // 初期は縦優先
        }

        // 移動
        Vector2 move = new Vector2(x, y) * speed;
        rb.linearVelocity = move;
    }
}

