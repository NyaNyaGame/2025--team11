using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FourDirMovement : MonoBehaviour
{
    public float speed = 5f;
    CharacterController cc;

    // -1 = none, 0 = horizontal, 1 = vertical
    int lastAxis = -1;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal"); // -1,0,1
        float y = Input.GetAxisRaw("Vertical");

        // キーが押された瞬間を見て優先軸を決める
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            lastAxis = 0;
        }
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            lastAxis = 1;
        }

        // 両方入力されている場合は lastAxis に応じて片方を無効化
        if (Mathf.Abs(x) > 0.01f && Mathf.Abs(y) > 0.01f)
        {
            if (lastAxis == 0) y = 0;
            else if (lastAxis == 1) x = 0;
            else
            {
                // 優先がまだ決まっていなければ横優先（任意）
                y = 0;
            }
        }

        Vector3 move = new Vector3(x, 0f, y);
        if (move.sqrMagnitude > 0.0001f)
        {
            move = move.normalized * speed;
        }

        cc.Move(move * Time.deltaTime);
    }
}
