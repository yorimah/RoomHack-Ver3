using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField, Header("あたっち")]
    RectTransform muskRect;
    [SerializeField]Vector2 muskPos;
    [SerializeField]Vector2 muskSize;

    [SerializeField, Header("あたっち")]
    GeneralUpdateText explainText;
    [SerializeField] Vector2 textPos;
    [SerializeField] string explains;

    private RectTransform explainTextRect;

    private void Awake()
    {
        if (explainText != null)
        {
            explainTextRect = explainText.GetComponent<RectTransform>();
        }
    }

    private void Update()
    {
        float t = 1f - Mathf.Pow(0.9f, Time.deltaTime * 60f);

        if (muskRect != null)
        {
            Vector2 moveVec = (muskPos - (Vector2)muskRect.localPosition) * t;
            muskRect.localPosition += (Vector3)moveVec;

            Vector2 scaleVec = (muskSize - muskRect.sizeDelta) * t;
            muskRect.sizeDelta += scaleVec;
        }

        if (explainText != null)
        {
            if (explainTextRect == null)
            {
                explainTextRect = explainText.GetComponent<RectTransform>();
            }
            if (explainTextRect != null)
            {
                explainTextRect.localPosition = textPos;
            }
            explainText.inputText = explains;
        }
    }

    public void SetStatus(TutorialData _data)
    {
        if (_data == null)
        {
            return;
        }
        muskPos = _data.muskPos;
        muskSize = _data.muskSize;
        textPos = _data.textPos;
        explains = _data.explains;
    }
}
