using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

public class ChatManager : MonoBehaviour
{
    int chatNumber = 0;

    [SerializeField] List<int> chatSide = new List<int>();
    [SerializeField] List<string> chatText = new List<string>();

    [SerializeField] List<string> tellerName = new List<string>();
    [SerializeField] List<GameObject> tellerIcon = new List<GameObject>();

    [SerializeField] GameObject chatBox_Left;
    [SerializeField] GameObject chatBox_Right;

    [SerializeField] GameObject chatEndObject;

    [SerializeField] GameObject boxPrefab;

    [SerializeField] GameObject nameTextBox;

    Text text_L;
    Text text_R;

    GameObject nowTextBox;
    Vector2 textBoxSize = Vector2.zero;
    int nowLine = 0;

    GameObject nowNameBox;


    string nowText = null;
    int textIndex;

    float timer = 0;
    [SerializeField] float textSpeed = 0.1f;
    bool textSkip = false;

    [SerializeField] RectTransform windowRect;
    [SerializeField, Header("生成位置")] Vector2 popPostion;
    [SerializeField, Header("ウィンドウの大きさ")] Vector2 windowSize;
    [SerializeField] float waitSeconds;

    private RectTransform nowTextBoxRect;

    private void Start()
    {
        _ = PopUpWindow();

        text_L = chatBox_Left.GetComponent<Text>();
        text_R = chatBox_Right.GetComponent<Text>();

        text_L.text = string.Empty;
        text_R.text = string.Empty;

        // 開始時に一個目のチャットが出るように
        LineBreak(2);
        if (chatText != null && chatNumber < chatText.Count)
        {
            nowText = chatText[chatNumber];
        }

        nowTextBox = Instantiate(boxPrefab, gameObject.transform.position + Vector3.up * 10, Quaternion.identity, this.transform);
        nowTextBox.transform.SetAsFirstSibling();
        nowTextBoxRect = nowTextBox.GetComponent<RectTransform>();

        textBoxSize.y++;
    }

    private void Update()
    {
        // チャット開始
        if (chatText != null && chatNumber < chatText.Count)
        {
            int currentSide = (chatSide != null && chatNumber < chatSide.Count) ? chatSide[chatNumber] : 0;
            int prevSide = (chatSide != null && chatNumber > 0 && chatNumber - 1 < chatSide.Count) ? chatSide[chatNumber - 1] : currentSide;

            // 待機中
            if (nowText == null)
            {
                // クリック時にテキストスタート
                if (Input.GetMouseButtonDown(0))
                {

                    // サイドの変更確認
                    if (chatNumber != 0 && currentSide != prevSide)
                    {
                        LineBreak(1);

                        textBoxSize = Vector2.zero;

                        nowTextBox = Instantiate(boxPrefab, new Vector2(0, 100), Quaternion.identity, this.transform);
                        nowTextBox.transform.SetAsFirstSibling();
                        nowTextBoxRect = nowTextBox.GetComponent<RectTransform>();
                    }

                    textBoxSize.y++;
                    LineBreak(1);
                    textIndex = 0;
                    nowText = chatText[chatNumber];
                }
            }
            else
            {
                // テキスト打ち込み
                timer += Time.deltaTime;

                if (textIndex < nowText.Length && (timer >= textSpeed || textSkip == true))
                {
                    char ch = nowText[textIndex];
                    if (currentSide == 0)
                    {
                        text_L.text += ch;
                    }
                    else
                    {
                        text_R.text += ch;
                    }

                    timer = 0;
                    textIndex++;

                    // テキストボックスの横幅増加
                    // indez最大値は超えない
                    if (textIndex > textBoxSize.x)
                    {
                        textBoxSize.x = textIndex;
                    }
                }

                NowBoxRectSet(nowTextBoxRect, currentSide, nowLine - (int)textBoxSize.y + 1, textBoxSize);

                // クリックでテキストスキップ
                if (Input.GetMouseButtonDown(0))
                {
                    textSkip = true;
                }

                // テキスト打ち込み終了文
                if (textIndex >= nowText.Length)
                {
                    chatNumber++;

                    textSkip = false;

                    nowText = null;
                }


            }
        }
        else
        {
            // チャット終了
            if (timer >= 1f)
            {
                chatEndObject.SetActive(true);


                if (Input.GetMouseButtonDown(0))
                {
                    this.gameObject.SetActive(false);
                }
            }
            else
            {
                timer += Time.deltaTime;
            }

        }
    }

    // 改行
    void LineBreak(int value)
    {
        for (int i = 0; i < value; i++)
        {
            text_L.text += "\n";
            text_R.text += "\n";
            nowLine++;
        }
    }

    // テキストボックスの位置、大きさ
    void NowBoxRectSet(RectTransform nowBoxRect, int side, int _line, Vector2 _boxSize)
    {
        if (nowBoxRect == null)
        {
            return;
        }
        Vector2 textSize = new Vector2(50, 55);
        float flameSize = 20;

        Vector2 rectPos = nowBoxRect.anchoredPosition;
        rectPos.x = (-500 + (textSize.x / 2 * _boxSize.x)) * (side == 0 ? 1 : -1);
        rectPos.y = -(textSize.y * _line + textSize.y / 2 * _boxSize.y);
        nowBoxRect.anchoredPosition = rectPos;

        Vector2 rectScale = nowBoxRect.sizeDelta;
        rectScale.x = (textSize.x * _boxSize.x) + flameSize;
        rectScale.y = (textSize.y * _boxSize.y) + flameSize;
        nowBoxRect.sizeDelta = rectScale;
    }

    public async UniTask PopUpWindow()
    {
        if (windowRect == null || windowSize.x <= 0f || windowSize.y <= 0f)
        {
            if (windowRect != null)
            {
                windowRect.localPosition = popPostion;
                windowRect.sizeDelta = windowSize;
            }
            return;
        }

        var token = this.GetCancellationTokenOnDestroy();
        windowRect.localPosition = popPostion;
        windowRect.sizeDelta += new Vector2(0, 10);
        try
        {
            while (windowRect.rect.width < windowSize.x)
            {
                windowRect.sizeDelta += new Vector2(windowSize.x / 10f, 0);
                await UniTask.WaitForSeconds(waitSeconds, cancellationToken: token);
            }
            while (windowRect.rect.height < windowSize.y)
            {
                windowRect.sizeDelta += new Vector2(0, windowSize.y / 10f);
                await UniTask.WaitForSeconds(waitSeconds, cancellationToken: token);
            }
            windowRect.sizeDelta = windowSize;
        }
        catch (System.OperationCanceledException)
        {
        }
    }

}
