using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameClearManager : MonoBehaviour
{
    [SerializeField]
    RectTransform redScreen_Up;

    [SerializeField]
    RectTransform redScreen_Down;

    [SerializeField]
    GameObject[] GameOverText;

    float moveValue;

    PlayerSaveData data;

    bool sequenceEnd;
    int skipValue = 1;

    private CancellationTokenSource cancellationTokenSource;
    private CancellationTokenSource linkedCts;
    private Text traceText;
    float plusTrace = 5;
    float trace;
    private bool isLoading = false;

    private void Start()
    {
        // セーブデータ読み込み
        data = SaveManager.Instance.Load();
        trace = data.trace;
        data.trace += plusTrace;
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.Save(data);
        }
        if (GameOverText.Length > 2 && GameOverText[2] != null)
            GameOverText[2].GetComponent<Text>().text = "stage : " + data.score_Stage;
        if (GameOverText.Length > 3 && GameOverText[3] != null)
            GameOverText[3].GetComponent<Text>().text = "destroy : " + data.score_DestoryEnemy;
        if (GameOverText.Length > 4 && GameOverText[4] != null)
            traceText = GameOverText[4].GetComponent<Text>();

        cancellationTokenSource = new CancellationTokenSource();
        linkedCts = CancellationTokenSource.CreateLinkedTokenSource(
            cancellationTokenSource.Token,
            this.GetCancellationTokenOnDestroy()
        );

        _ = GameOverSequence(linkedCts.Token);

        if (SeManager.Instance != null) SeManager.Instance.Play("StageClear");
    }

    private void OnDestroy()
    {
        cancellationTokenSource?.Cancel();
        linkedCts?.Dispose();
        linkedCts = null;
        cancellationTokenSource?.Dispose();
        cancellationTokenSource = null;
    }

    async UniTask GameOverSequence(CancellationToken token)
    {
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(skipValue), ignoreTimeScale: true, cancellationToken: token);

            for (int i = 0; i < 100; i++)
            {
                moveValue++;
                token.ThrowIfCancellationRequested();

                redScreen_Up.anchoredPosition = new Vector2(0, 270 + moveValue * 4);
                redScreen_Down.anchoredPosition = new Vector2(0, -270 - moveValue * 4);
                if (skipValue == 1)
                {
                    await UniTask.Yield(token);
                }
            }

            await UniTask.Delay(TimeSpan.FromSeconds(0.5f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            GameOverText[0].SetActive(true);

            await UniTask.Delay(TimeSpan.FromSeconds(1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            GameOverText[1].SetActive(true);

            await UniTask.Delay(TimeSpan.FromSeconds(0.5f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            GameOverText[2].SetActive(true);

            await UniTask.Delay(TimeSpan.FromSeconds(0.5f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            GameOverText[3].SetActive(true);
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            GameOverText[4].SetActive(true);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + PlusTrace " + plusTrace.ToString("F1");
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f * skipValue), ignoreTimeScale: true, cancellationToken: token);

            while (trace < data.trace)
            {
                trace += 0.1f;
                plusTrace -= 0.1f;
                if (plusTrace <= 0)
                {
                    plusTrace = 0;
                }
                if (trace >= data.trace)
                {
                    trace = data.trace;
                }
                if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + PlusTrace " + plusTrace.ToString("F1");
                await UniTask.Delay(TimeSpan.FromSeconds(0.01f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            }
            trace = data.trace;
            plusTrace = 0;
            await UniTask.Delay(TimeSpan.FromSeconds(0.5f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + PlusTrace " + plusTrace.ToString("F1");
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + PlusTrace " + plusTrace.ToString("F0");
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + PlusTrac";
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + PlusT";
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1") + " + Pl";
            await UniTask.Delay(TimeSpan.FromSeconds(0.1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            if (traceText != null) traceText.text = "Trace : " + trace.ToString("F1");
            await UniTask.Delay(TimeSpan.FromSeconds(1f * skipValue), ignoreTimeScale: true, cancellationToken: token);
            GameOverText[5].SetActive(true);

            sequenceEnd = true;
        }
        catch (OperationCanceledException)
        {
        }
    }

    [SerializeField]
    StageDataBank stageDataBank;
    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (sequenceEnd && !isLoading)
            {
                isLoading = true;
                cancellationTokenSource?.Cancel();
                if (stageDataBank != null && stageDataBank.dataList != null
                    && data.selectStageNo >= 0 && data.selectStageNo < stageDataBank.dataList.Count)
                {
                    data.maney += stageDataBank.dataList[data.selectStageNo].reward;
                }
                SaveManager.Instance.Save(data);
                if (BgmManager.Instance != null) BgmManager.Instance.StopImmediately();
                SceneManager.LoadScene("YoriTestScene");
            }
            else
            {
                skipValue = 0;
            }
        }
    }
}
