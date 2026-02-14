using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using TMPro;

// 話者の位置を定義するための列挙型
public enum SpeakerSide2 {
    None,
    Left,
    Right
}

// ストーリーの1行のデータを保持するクラス
[System.Serializable]
public class EnhancedStoryLine
{
    [Tooltip("話者の名前")]
    public string speakerName;
    [Tooltip("表示するセリフ")]
    [TextArea(3, 5)]
    public string dialogueText;
    
    // 背景画像の設定 (変更がある場合のみ設定)
    [Tooltip("この行で表示する背景スプライト (設定しない場合は変更なし)")]
    public Sprite backgroundSprite; 

    [Tooltip("左キャラの表情インデックス (0から始まる)")]
    public int leftExpressionIndex;
    [Tooltip("右キャラの表情インデックス (0から始まる)")]
    public int rightExpressionIndex;

    [Tooltip("現在話しているキャラクター")]
    public SpeakerSide activeSpeaker;

    [Tooltip("セリフウィンドウを暗くするかどうか")]
    public bool darkenDialogueWindow = false; 
}

public class DialogueManager2 : MonoBehaviour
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
    [Tooltip("背景を表示するためのImage")]
    public Image sceneBackgroundImage; 
    [Tooltip("白くフェードイン/アウトするための前面のImage (Canvas全体を覆うように配置)")]
    public Image fadeImage; 
    [Tooltip("セリフウィンドウの背景Image（暗転効果用）")]
    public Image dialogueWindowImage; 
    
    // --- キャラクターリソース ---
    [Header("Character Resources")]
    public Sprite[] leftExpressions;
    public Sprite[] rightExpressions;

    // --- 設定値 ---
    [Header("Settings")]
    [Tooltip("文字送り速度（1文字あたりの秒数）")]
    public float typingSpeed = 0.05f;
    [Tooltip("フェードアウト/インにかかる時間（0.5秒推奨）")]
    public float fadeDuration = 0.5f; 
    [Tooltip("ストーリー終了後に遷移するシーン名")]
    public string nextSceneName = "NextScene";
    
    [Header("Story Data")]
    public List<EnhancedStoryLine> storyLines;

    // --- 内部状態 ---
    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool storyFinished = false;
    private bool isChangingBackground = false; // 背景切り替え中フラグ
    private Sprite currentBackground = null; // 現在表示中の背景スプライト

    private const float InactiveAlpha = 0.5f; 
    private const float ActiveAlpha = 1.0f;   

    void Start()
    {
        // UI初期化
        nameText.text = "";
        dialogueText.text = "";
        
        // フェードImageを透明に初期化
        if (fadeImage != null)
        {
            fadeImage.color = Color.clear;
            fadeImage.gameObject.SetActive(true);
        }

        // 初期背景の設定
        if (storyLines != null && storyLines.Count > 0 && storyLines[0].backgroundSprite != null)
        {
            if (sceneBackgroundImage != null)
            {
                sceneBackgroundImage.sprite = storyLines[0].backgroundSprite;
            }
            currentBackground = storyLines[0].backgroundSprite;
        }

        if (storyLines == null || storyLines.Count == 0)
        {
            Debug.LogError("ストーリーデータが設定されていません。");
            return;
        }

        // 最初の行を表示
        ShowNextLine();
    }

    void Update()
    {
        // 背景切り替え中や文字送り中は入力を制限
        if (isChangingBackground) return;

        if (Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                // 文字送りを中断し、全文を即時表示
                StopAllCoroutines();
                if(currentLineIndex > 0)
                {
                    dialogueText.text = storyLines[currentLineIndex - 1].dialogueText;
                }
                isTyping = false;
            }
            else
            {
                // 次の行へ進む
                ShowNextLine();
            }
        }
    }

    // --- メイン処理 ---
    private void ShowNextLine()
    {
        if (storyFinished)
        {
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                SceneManager.LoadScene(nextSceneName);
            }
            return;
        }

        if (currentLineIndex < storyLines.Count)
        {
            EnhancedStoryLine currentLine = storyLines[currentLineIndex];

            // 背景変更チェック: スプライトが設定されており、現在の背景と異なる場合
            if (currentLine.backgroundSprite != null && currentLine.backgroundSprite != currentBackground)
            {
                // 背景切り替えコルーチンを開始
                StartCoroutine(ChangeBackgroundWithFade(currentLine));
            }
            else
            {
                // 背景変更がない場合はセリフをそのまま表示
                DisplayStoryLine(currentLine);
            }
            
            currentLineIndex++;
        }
        else
        {
            // 全てのセリフを読み終えた
            storyFinished = true;
            nameText.text = "";
            dialogueText.text = "クリックして次のシーンへ...";
        }
    }

    // --- 背景切り替えコルーチン ---
    private IEnumerator ChangeBackgroundWithFade(EnhancedStoryLine currentLine)
    {
        isChangingBackground = true;
        
        // 1. 白くフェードアウト (画面が真っ白になる)
        // ここで白い色 (Color.white) にフェードインさせる
        yield return StartCoroutine(FadeToColor(fadeImage, Color.white, fadeDuration));

        // 2. 背景画像を変更
        if (sceneBackgroundImage != null)
        {
            sceneBackgroundImage.sprite = currentLine.backgroundSprite;
            currentBackground = currentLine.backgroundSprite;
        }
        
        // 3. フェードイン (白から透明へ戻る)
        // ここで透明な色 (Color.clear) にフェードアウトさせる
        yield return StartCoroutine(FadeToColor(fadeImage, Color.clear, fadeDuration));

        // 4. セリフを表示
        DisplayStoryLine(currentLine);

        isChangingBackground = false;
    }

    // StoryLineの内容を実際にUIに表示する関数
    private void DisplayStoryLine(EnhancedStoryLine currentLine)
    {
        // 1. キャラクターの表情を更新
        SetCharacterExpression(leftCharacterImage, leftExpressions, currentLine.leftExpressionIndex);
        SetCharacterExpression(rightCharacterImage, rightExpressions, currentLine.rightExpressionIndex);

        // 2. 話者名とセリフテキストを更新
        nameText.text = currentLine.speakerName;
        
        // 3. 話者に応じてキャラクターのハイライトを切り替え
        HighlightSpeaker(currentLine.activeSpeaker);
        
        // 4. 文字送りコルーチンを開始
        StartCoroutine(TypeSentence(currentLine.dialogueText));

        // 5. セリフ枠の暗転演出
        SetDialogueWindowDarkness(currentLine.darkenDialogueWindow);
    }
    
    // --- ヘルパー関数とコルーチン ---

    // 指定された色へフェードするコルーチン (フェードアウト/イン共通)
    private IEnumerator FadeToColor(Image image, Color targetColor, float duration)
    {
        if (image == null) yield break;

        Color startColor = image.color;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            image.color = Color.Lerp(startColor, targetColor, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        image.color = targetColor;
    }
    
    // キャラクターの表情を切り替える
    private void SetCharacterExpression(Image characterImage, Sprite[] expressions, int expressionIndex)
    {
        if (characterImage == null || expressions == null) return;
        
        if (expressionIndex >= 0 && expressionIndex < expressions.Length && expressions[expressionIndex] != null)
        {
            characterImage.sprite = expressions[expressionIndex];
            characterImage.gameObject.SetActive(true);
        }
        else
        {
            // スプライトが設定されていない、またはインデックスが不正な場合は非表示に
            characterImage.gameObject.SetActive(false);
        }
    }

    // 話者のハイライトを切り替える
    private void HighlightSpeaker(SpeakerSide activeSpeaker)
    {
        if (activeSpeaker == SpeakerSide.Left)
        {
            SetImageAlpha(leftCharacterImage, ActiveAlpha);
            SetImageAlpha(rightCharacterImage, InactiveAlpha);
        }
        else if (activeSpeaker == SpeakerSide.Right)
        {
            SetImageAlpha(leftCharacterImage, InactiveAlpha);
            SetImageAlpha(rightCharacterImage, ActiveAlpha);
        }
        else // SpeakerSide.None の場合
        {
            SetImageAlpha(leftCharacterImage, InactiveAlpha);
            SetImageAlpha(rightCharacterImage, InactiveAlpha);
        }
    }

    // Imageのアルファ値を設定する
    private void SetImageAlpha(Image img, float alpha)
    {
        if (img != null)
        {
            Color color = img.color;
            color.a = alpha;
            img.color = color;
        }
    }

    // セリフ枠の暗転効果を設定する
    private void SetDialogueWindowDarkness(bool darken)
    {
        if (dialogueWindowImage != null)
        {
            // 暗転する場合、色を暗くする (アルファ値は保持)
            Color targetColor = darken 
                ? new Color(0.1f, 0.1f, 0.1f, dialogueWindowImage.color.a) 
                : new Color(1f, 1f, 1f, dialogueWindowImage.color.a); 
            
            dialogueWindowImage.color = targetColor;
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
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }
}