using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class TraceView : MonoBehaviour
{
    [Inject]
    private IGetTrace getTrace;

    private float traceFloat;

    [SerializeField,Header("TraceText")]
    private Text traceText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (traceText == null)
        {
            traceText = GetComponent<Text>();
        }
        if (getTrace != null && traceText != null)
        {
            traceFloat = getTrace.GetTrace();
            traceText.text = "Trace : " + traceFloat.ToString("F1");
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (getTrace == null || traceText == null)
        {
            return;
        }
        float currentTrace = getTrace.GetTrace();
        if (traceFloat != currentTrace)
        {
            traceFloat = currentTrace;
            traceText.text = "Trace : " + traceFloat.ToString("F1");
        }
    }
}
