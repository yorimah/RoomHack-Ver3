using UnityEngine;
using UnityEngine.UI;

public class GeneralUpdateText : MonoBehaviour
{
    public string inputText = "hello world";
    public int delay = 0;
    public bool isRunning = false;

    string nowText;
    string lastRawInput;

    int timer = 0;
    int textIndex = 0;
    int lastDisplayedIndex = -1;
    Text dispText;
    
    void Awake()
    {
        dispText = GetComponent<Text>();
    }
    
    void Update()
    {
        if (dispText == null)
        {
            return;
        }

        string safeInput = inputText ?? string.Empty;

        // テキストが変更されたらリセット
        if (safeInput != lastRawInput || !isRunning)
        {
            bool textChanged = safeInput != lastRawInput;
            if (textChanged)
            {
                lastRawInput = safeInput;
                nowText = safeInput.Replace("\\n", "\n");
                DispTextReset();
            }
            else if (!isRunning && textIndex != 0)
            {
                DispTextReset();
            }
        }

        // 起動中
        if (isRunning && nowText != null)
        {
            // ディレイ0以下なら即座に全文出る
            if (delay <= 0)
            {
                textIndex = nowText.Length;
            }
            else if (textIndex < nowText.Length)
            {
                if (timer >= delay)
                {
                    textIndex++;
                    timer = 0;
                }

                timer++;
            }
        }
        else
        {
            textIndex = 0;
        }

        // テキスト表示（変化時のみ更新）
        if (nowText != null && textIndex != lastDisplayedIndex)
        {
            dispText.text = nowText.Substring(0, textIndex);
            lastDisplayedIndex = textIndex;
        }
    }

    private void OnEnable()
    {
        // 起動時や、Activeになった時にリセット
        DispTextReset();
    }

    // テキスト再生
    public void DispTextReset()
    {
        if (dispText != null)
        {
            dispText.text = string.Empty;
        }
        textIndex = 0;
        timer = 0;
        lastDisplayedIndex = -1;
    }
}
