using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class FloorInformationManager : MonoBehaviour
{
    [Inject]
    IGetCleaFlag floorData;

    [Inject]
    IGetSaveData getSaveData;

    PlayerSaveData saveData;

    [SerializeField] GeneralUpdateText floorText;
    [SerializeField] GeneralUpdateText readyText;

    [SerializeField] Text timerText;

    [SerializeField] Text effectTimerText;
    float effectTimerNum = 0;

    //[SerializeField] Image startScreen;
    //[SerializeField] Image clearScreen;
    //[SerializeField] Image redScreen;
    [SerializeField] Image bandScreen;

    //float startTransparency = 0;
    //float clearTransparency = 0;
    //float redScreenPosY = 0;


    bool isClearTrigger = false;
    bool isStartSequenceRunning = false;
    Text readyTextComponent;

    private void Start()
    {
        //EffectManager.Instance.ActEffect(EffectManager.EffectType.Time, new Vector2(0, 6));

        saveData = getSaveData != null ? getSaveData.GetPlayerSaveData() : null;
        readyTextComponent = readyText != null ? readyText.GetComponent<Text>() : null;

        StartCoroutine(StartSequence());

        if (EffectScreenManager.Instance != null)
        {
            EffectScreenManager.Instance.SetScreenOpacity(0, 1);
            EffectScreenManager.Instance.ScreenFade(0, 0.98f);
        }

        Debug.Log("SE_FloorReady");
    }

    private void OnDestroy()
    {
        if (isStartSequenceRunning && GameTimer.Instance != null)
        {
            GameTimer.Instance.playTime = 1;
        }
    }

    private void Update()
    {
        if (effectTimerText != null && effectTimerText.gameObject.activeSelf && (floorData == null || !floorData.isClear))
        {
            if (effectTimerNum < 10)
            {
                effectTimerNum = Mathf.Min(10f, effectTimerNum + Time.deltaTime * 10 / 3);
                effectTimerText.text = effectTimerNum.ToString("00.00");
            }
        }

        if (floorData != null && floorData.isClear)
        {
            if (!isClearTrigger)
            {
                bandScreen.gameObject.SetActive(true);
                floorText.gameObject.SetActive(true);
                floorText.inputText = "FLOOR CLEAR";

                effectTimerText.gameObject.SetActive(true);

                if (EffectScreenManager.Instance != null)
                {
                    EffectScreenManager.Instance.SetScreenOpacity(1, 0.25f);
                    EffectScreenManager.Instance.ScreenFade(1, 0.95f);
                }
                isClearTrigger = true;
            }
            if (effectTimerText != null && timerText != null)
            {
                effectTimerText.text = timerText.text;
            }
        }
    }

    IEnumerator StartSequence()
    {
        isStartSequenceRunning = true;
        bandScreen.gameObject.SetActive(true);

        timerText.gameObject.SetActive(false);
        floorText.gameObject.SetActive(true);
        int nowFloor = (saveData != null ? saveData.nowFloor : 0) + 1;
        floorText.inputText = "FLOOR " + nowFloor;
        if (readyTextComponent != null)
        {
            readyTextComponent.color = new Color32(255, 86, 81, 192);
        }
        readyText.inputText = "loading...";

        if (GameTimer.Instance != null) GameTimer.Instance.playTime = 0;

        SeManager.Instance.Play("StageAct_1");

        yield return new WaitForSeconds(1f);

        SeManager.Instance.Play("StageAct_2");

        yield return new WaitForSeconds(1f);

        SeManager.Instance.Play("StageAct_3");

        yield return new WaitForSeconds(1f);

        if (readyTextComponent != null)
        {
            readyTextComponent.color = new Color32(26, 215, 115, 192);
        }
        readyText.inputText = "READY";
        readyText.delay = 0;

        yield return new WaitForSeconds(0.5f);

        timerText.gameObject.SetActive(true);
        floorText.gameObject.SetActive(false);
        readyText.gameObject.SetActive(false);
        effectTimerText.gameObject.SetActive(false);

        if (GameTimer.Instance != null) GameTimer.Instance.playTime = 1;
        isStartSequenceRunning = false;

        if (EffectScreenManager.Instance != null)
        {
            EffectScreenManager.Instance.SetScreenOpacity(1, 0.25f);
            EffectScreenManager.Instance.ScreenFade(1, 0.95f);
        }
        Debug.Log("SE_FloorStart");
        SeManager.Instance.Play("StageAct_4");

        bandScreen.gameObject.SetActive(false);

    }
}
