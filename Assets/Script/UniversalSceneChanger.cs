using UnityEngine;
using UnityEngine.SceneManagement;

public class UniversalSceneChanger : MonoBehaviour
{
    // 遷移先のシーン名をInspectorから設定できるようにします
    [SerializeField]
    private string nextSceneName = "Adventure"; 
    
    void Update()
    {
        // どのキーでも（マウスのクリックやコントローラーのボタンも含む）
        // 押された瞬間にtrueを返します。
        if (Input.anyKeyDown) 
        {
            // 設定した名前のシーンに遷移します
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
