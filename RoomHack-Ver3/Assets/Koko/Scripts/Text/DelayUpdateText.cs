using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DelayUpdateText : MonoBehaviour
{
    // 試作品
    // GeneralUpdateTextを使ってね

    [SerializeField]
    float delay = 0;

    private static readonly WaitForEndOfFrame waitEndOfFrame = new WaitForEndOfFrame();

    string inputText;
    Text dispText;

    private void Awake()
    {
        dispText = GetComponent<Text>();
        if (dispText != null)
        {
            inputText = dispText.text ?? string.Empty;
        }
    }

    private void OnEnable()
    {
        StartCoroutine(TextUpdate());
    }


    IEnumerator TextUpdate()
    {
        if (dispText == null)
        {
            yield break;
        }

        if (inputText == null)
        {
            inputText = dispText.text ?? string.Empty;
        }

        dispText.text = string.Empty;

        for (int idx = 0; idx < inputText.Length; idx++)
        {
            dispText.text = inputText.Substring(0, idx + 1);
            for (int i = 0; i < delay; i++)
            {
                yield return waitEndOfFrame;
            }
        }

    }

}
