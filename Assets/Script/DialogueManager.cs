using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro; // Text Mesh Proを使用するため

// 話者の位置を定義するための列挙型
public enum SpeakerSide {
    None, // キャラクター非表示
    Left, // 左のキャラクター
    Right // 右のキャラクター
}

// ストーリーの1行のデータを保持するクラス
// Inspectorで編集可能にするために[System.Serializable]を付与
[System.Serializable]
public class StoryLine
{
    [Tooltip("話者の名前")]
    public string speakerName;
    [Tooltip("表示するセリフ")]
    [TextArea(3, 5)]
    public string dialogueText;
    
    // 表情インデックスの例: 0=通常, 1=笑顔, 2=怒り, 3=悲しみ など
    [Tooltip("左キャラの表情インデックス (0から始まる)")]
    public int leftExpressionIndex;
    [Tooltip("右キャラの表情インデックス (0から始まる)")]
    public int rightExpressionIndex;

    [Tooltip("現在話しているキャラクター")]
    public SpeakerSide activeSpeaker;

    [Tooltip("背景を暗くするかどうか（演出用）")]
    public bool darkenBackground = false;
}

public class DialogueManager : MonoBehaviour
{
    // --- UI要素 ---
    [Header("UI Components")]
    [Tooltip("話者名を表示するTextMeshProUGUI")]
    public TextMeshProUGUI nameText;
    [Tooltip("セリフを表示するTextMeshProUGUI")]
    public TextMeshProUGUI dialogueText;
    [Tooltip("左キャラクターのImageコンポーネント")]
    public Image leftCharacterImage;
    [Tooltip("右キャラクターのImageコンポーネント")]
    public Image rightCharacterImage;
    [Tooltip("全体の背景または対話ウィンドウのImage（暗転効果用）")]
    public Image backgroundImage; 
    
    // --- キャラクターリソース ---
    [Header("Character Resources")]
    [Tooltip("左キャラクターの表情スプライト配列。インデックスはStoryLineで使用")]
    public Sprite[] leftExpressions;
    [Tooltip("右キャラクターの表情スプライト配列。インデックスはStoryLineで使用")]
    public Sprite[] rightExpressions;

    // --- 設定値 ---
    [Header("Settings")]
    [Tooltip("文字送り速度（1文字あたりの秒数）")]
    public float typingSpeed = 0.05f;
    [Tooltip("ストーリー終了後に遷移するシーン名")]
    public string nextSceneName = "NextScene";
    
    [Header("Story Data")]
    [Tooltip("表示するストーリーの全データ")]
    public List<StoryLine> storyLines;

    // --- 内部状態 ---
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool storyFinished = false;

    private const float InactiveAlpha = 0.5f; // 非アクティブなキャラの不透明度
    private const float ActiveAlpha = 1.0f;   // アクティブなキャラの不透明度

    void Start()
    {
        // UIコンポーネントの初期化（非表示やクリア）
        nameText.text = "";
        dialogueText.text = "";
        
        // 初期状態ではキャラクター画像を非表示または設定（Inspectorで設定されていれば）
        leftCharacterImage.gameObject.SetActive(true);
        rightCharacterImage.gameObject.SetActive(true);

        // ストーリーが設定されているか確認して開始
        if (storyLines == null || storyLines.Count == 0)
        {
            Debug.LogError("ストーリーデータが設定されていません。Inspectorを確認してください。");
            return;
        }

        // 最初の行を表示
        ShowNextLine();
    }

    void Update()
    {
        // マウスクリック（または画面タップ）を検出
        if (Input.GetMouseButtonDown(0))
        {
            // 文字送り中にクリックされた場合
            if (isTyping)
            {
                // 文字送りを中断し、全文を即時表示
                StopAllCoroutines();
                dialogueText.text = storyLines[currentLineIndex - 1].dialogueText;
                isTyping = false;
            }
            // 文字送りが完了している場合
            else
            {
                // 次の行へ進む
                ShowNextLine();
            }
        }
    }

    // 次のストーリーラインを表示する関数
    private void ShowNextLine()
    {
        // ストーリーが既に終了している場合は、シーン遷移
        if (storyFinished)
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                Debug.Log($"全てのセリフが終了しました。シーン '{nextSceneName}' に遷移します。");
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.LogWarning("全てのセリフが終了しましたが、遷移先のシーン名が設定されていません。");
            }
            return;
        }

        // 現在の行データを取得
        if (currentLineIndex < storyLines.Count)
        {
            StoryLine currentLine = storyLines[currentLineIndex];

            // 1. キャラクターの表情を更新
            SetCharacterExpression(leftCharacterImage, leftExpressions, currentLine.leftExpressionIndex);
            SetCharacterExpression(rightCharacterImage, rightExpressions, currentLine.rightExpressionIndex);

            // 2. 話者名とセリフテキストを更新
            nameText.text = currentLine.speakerName;
            
            // 3. 話者に応じてキャラクターのハイライトを切り替え
            HighlightSpeaker(currentLine.activeSpeaker);
            
            // 4. 文字送りコルーチンを開始
            StartCoroutine(TypeSentence(currentLine.dialogueText));

            // 5. 背景を暗くする演出 (オプション)
            SetBackgroundDarkness(currentLine.darkenBackground);
            
            currentLineIndex++;
        }
        else
        {
            // 全てのセリフを読み終えた
            storyFinished = true;
            // 最後のセリフ表示後、再度クリックでシーン遷移するためにUIをクリアするなどしても良い
            nameText.text = "";
            dialogueText.text = "クリックして次のシーンへ...";
        }
    }

    // 指定されたキャラクター画像の表情を切り替えるヘルパー関数
    private void SetCharacterExpression(Image characterImage, Sprite[] expressions, int expressionIndex)
    {
        if (characterImage == null || expressions == null || expressions.Length == 0)
        {
            return;
        }
        
        // インデックスが有効な範囲内かチェック
        if (expressionIndex >= 0 && expressionIndex < expressions.Length)
        {
            characterImage.sprite = expressions[expressionIndex];
            characterImage.gameObject.SetActive(true);
        }
        else
        {
            // スプライトが設定されていない、またはインデックスが不正な場合は非表示に
            characterImage.gameObject.SetActive(false);
            Debug.LogWarning("キャラクター画像または表情スプライトが設定されていません、またはインデックスが不正です。");
        }
    }

    // 話者のハイライトを切り替える関数
    private void HighlightSpeaker(SpeakerSide activeSpeaker)
    {
        // どちらもアクティブでない場合は両方を薄暗くする
        if (activeSpeaker == SpeakerSide.None)
        {
            SetImageAlpha(leftCharacterImage, InactiveAlpha);
            SetImageAlpha(rightCharacterImage, InactiveAlpha);
            return;
        }

        // 左がアクティブ
        if (activeSpeaker == SpeakerSide.Left)
        {
            SetImageAlpha(leftCharacterImage, ActiveAlpha);
            SetImageAlpha(rightCharacterImage, InactiveAlpha);
        }
        // 右がアクティブ
        else if (activeSpeaker == SpeakerSide.Right)
        {
            SetImageAlpha(leftCharacterImage, InactiveAlpha);
            SetImageAlpha(rightCharacterImage, ActiveAlpha);
        }
    }

    // Imageのアルファ値を設定するヘルパー
    private void SetImageAlpha(Image img, float alpha)
    {
        if (img != null)
        {
            Color color = img.color;
            color.a = alpha;
            img.color = color;
        }
    }

    // 背景の暗転効果を設定する関数
    private void SetBackgroundDarkness(bool darken)
    {
        if (backgroundImage != null)
        {
            // フェード効果をつけても良いですが、ここではシンプルに色を切り替えます
            backgroundImage.color = darken ? new Color(0.1f, 0.1f, 0.1f, 1f) : Color.white;
        }
    }

    // セリフを文字送りで表示するコルーチン
    private IEnumerator TypeSentence(string sentence)
    {
        isTyping = true;
        dialogueText.text = "";
        
        foreach (char letter in sentence.ToCharArray())
        {
            dialogueText.text += letter;
            // 1文字表示ごとに待機
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
}

