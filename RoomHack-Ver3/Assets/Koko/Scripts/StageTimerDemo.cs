using UnityEngine;
using UnityEngine.UI;
using Zenject;
public class StageTimerDemo : MonoBehaviour
{
    [SerializeField]
    float stageTime = 10;

    [SerializeField]
    bool isDebug = false;

    float timer = 0;

    [Inject]
    ISetTimer setTime;

    [Inject]
    IGetTime getTime;

    [Inject]
    ISetHitPoint setHitPoint;
    public float GetTimer
    {
        get => getTime != null ? getTime.gameTime : 0f;
        private set { }
    }

    Text dispText;

    bool isDeadLineTriggered = false;

    private void Start()
    {
        dispText = GetComponent<Text>();
        if (setTime != null)
        {
            setTime.SetInitialTime(stageTime);
        }
    }


    private void Update()
    {
        if (!isDebug && setTime != null) setTime.GameTime();

        if (getTime == null)
        {
            return;
        }
        if (dispText != null)
        {
            dispText.text = Mathf.Max(0f, getTime.gameTime).ToString("00.00");
        }

        if (getTime.gameTime <= 0 && !isDeadLineTriggered)
        {
            isDeadLineTriggered = true;
            setHitPoint?.DeadLineDamage();
        }
    }


}
public class GameTimeHolder : ISetTimer, IGetTime
{

    public float gameTime { get; private set; }

    public GameTimeHolder()
    {
        gameTime = 10;
    }

    public void SetInitialTime(float time)
    {
        gameTime = Mathf.Max(0f, time);
    }

    public void GameTime()
    {
        if (gameTime > 0f)
        {
            gameTime = Mathf.Max(0f, gameTime - GameTimer.Instance.GetScaledDeltaTime());
        }
    }
}

public interface ISetTimer
{
    public void GameTime();
    public void SetInitialTime(float time);
}

public interface IGetTime
{
    public float gameTime { get; }
}