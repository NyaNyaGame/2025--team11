using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class SceneChanger : MonoBehaviour
{
    public Button[] buttons;

    // Start is called before the first frame update
    void Start()
    {
        foreach (Button button in buttons)
        {
            button.onClick.AddListener(() => OnButtonClick(button));
        }

    }

    // Update is called once per frame
    void Update()
    {

    }
    /*SceneviewのCanvasにStartという名前のボタンを設置しこのスクリプトを設置したオブジェクトのボタンのリストに
    Startボタンを入れることでシーン遷移ができる。*/
    void OnButtonClick(Button clickedButton)
    {

        if (clickedButton.name == "Retry")
        {
            SceneManager.LoadScene("GamingScene");
        }
        if (clickedButton.name == "Quit")
        {
            SceneManager.LoadScene("TitleScene");
        }
    }
    void OnDestroy()
    {
        // リスナーを解除
        foreach (Button button in buttons)
        {
            button.onClick.RemoveAllListeners();
        }
    }

}
