using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class ToolManager : MonoBehaviour
{
    // Singletonパターン
    public static ToolManager Instance { get; private set; }
    private void Awake()
    {
        // 重複を防止
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    [SerializeField, Header("アタッチされたし")]
    public ToolDataBank toolDataBank;

    [SerializeField, Header("アタッチされたし")]
    ToolUIController toolUIController;

    [SerializeField, Header("アタッチされたし")]
    DeckSystem deckSystem;

    [SerializeField, Header("アタッチされたし")]
    RamUIDisp ramUIDisp;

    [SerializeField, Header("アタッチされたし")]
    CameraPositionController cameraPositionController;

    List<bool> handCostList = new List<bool>();
    List<bool> handPlayList = new List<bool>();

    bool isRebootHandStay = false;

    GameObject targetObject;

    [Inject]
    public IUseableRam useableRam;

    public delegate void ToolPlayAction();
    public ToolPlayAction toolPlayAction = () => { };


    [Inject]
    IPlayerInput playerInput;

    private void Start()
    {
        deckSystem.toolDataBank = toolDataBank;
        deckSystem.DeckSystemStart();

        toolUIController.ToolUIControllerStart();

        for (int i = 0; i < useableRam.HandMaxSize; i++)
        {
            //Debug.Log("hikimasita");
            DeckDraw();
        }

    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Update()
    {

        // ハッキング
        //if (GameTimer.Instance.playTime == 1)
        {
            ramUIDisp.willUseRam = 0;
            targetObject = null;

            GameObject currentTarget = cameraPositionController != null ? cameraPositionController.targetObject : null;
            IHackObject hackObj = null;
            if (currentTarget != null)
            {
                currentTarget.TryGetComponent<IHackObject>(out hackObj);
            }

            // 選択インデックスを先に更新（1フレーム遅延防止）
            toolUIController.SelectIndexCheck();

            // 手札チェック
            for (int i = 0; i < deckSystem.toolHand.Count; i++)
            {
                ToolTag hand = deckSystem.toolHand[i];

                // コストが足りるかチェック
                handCostList[i] = false;
                if (deckSystem.ReturnToolCost(hand) <= useableRam.RamNow)
                {
                    handCostList[i] = true;
                }

                // 対象取れてるかチェック
                handPlayList[i] = false;
                if (hackObj != null && hackObj.cantHackToolType != null)
                {
                    bool isValidType = toolDataBank != null
                        && toolDataBank.TryGetToolData(hand, out var handData)
                        && !hackObj.cantHackToolType.Contains(handData.toolType);
                    // DeadRock / WeponGlitch は EnemyBase のみ対象（Armorust は Door / DetonationObject も可）
                    bool isEnemyOnlyBlocked = (hand == ToolTag.DeadRock || hand == ToolTag.WeponGlitch)
                        && currentTarget.GetComponent<EnemyBase>() == null;
                    if (isValidType && !isEnemyOnlyBlocked)
                    {
                        targetObject = currentTarget;
                        handPlayList[i] = true;
                    }
                }

                // 対象不要ツールならタゲなしでもプレイ可能
                if (!deckSystem.ReturnToolNeedTarget(hand))
                {
                    //Debug.Log(hand + "は対象不要");
                    handPlayList[i] = true;
                }

                // マウスがハンドのツールを選択しているなら
                if (toolUIController.isHandOn && toolUIController.selectIndex == i)
                {
                    // 消費RAM表示
                    ramUIDisp.willUseRam = deckSystem.ReturnToolCost(hand);

                    // 右クリック入力 ゲーム停止中・ハック時間外は使用不可
                    if (Input.GetKeyDown(KeyCode.Mouse1)
                        && GameTimer.Instance != null
                        && GameTimer.Instance.playTime > 0
                        && GameTimer.Instance.IsHackTime)
                    {
                        // プレイ可能ならGO
                        if (handCostList[i] && handPlayList[i])
                        {
                            deckSystem.ToolCostUse(hand);
                            HandPlay(i, targetObject);
                            toolPlayAction();
                            break;
                        }
                    }
                }
            }

            // 手札チェックの結果をToolUIControllerに入力
            toolUIController.handCostList = handCostList;
            toolUIController.handPlayList = handPlayList;
        }
        
        if (GameTimer.Instance == null || !GameTimer.Instance.IsHackTime)
        {
            ramUIDisp.willUseRam = 0;
        }

        toolUIController.ToolUIControllerUpdate(true);
    }


    public void DeckDraw()
    {
        ToolTag drawTool = deckSystem.DeckDraw();

        // デッキ切れチェック
        if (drawTool != ToolTag.none)
        {
            toolUIController.DeckDraw(drawTool);

            handCostList.Add(false);
            handPlayList.Add(false);
        }
        else
        {
            // 万一 ToolTag.none が手札に入っていた場合は取り除いて配列長を保つ
            if (deckSystem.toolHand.Count > handCostList.Count)
            {
                deckSystem.toolHand.RemoveAt(deckSystem.toolHand.Count - 1);
            }
            if (deckSystem.toolTrash.Count != 0)
            {
                TrashRefresh();
                DeckDraw();
            }
        }

    }

    // 手札のカードを使い、トラッシュする
    void HandPlay(int _index, GameObject _target)
    {
        deckSystem.HandPlay(_index, _target);
        HandTrash(_index);
        if (SeManager.Instance != null)
        {
            SeManager.Instance.Play("toolPlay");
        }
    }

    public void ChangeRam(float changeRam)
    {
        useableRam.RamChange(changeRam);
    }

    // ハンドをトラッシュする
    public void HandTrash(int _index)
    {
        if (deckSystem == null || _index < 0 || _index >= deckSystem.toolHand.Count)
        {
            return;
        }
        deckSystem.HandTrash(_index);
        if (toolUIController != null)
        {
            toolUIController.HandTrash(_index);
        }

        if (_index < handCostList.Count)
        {
            handCostList.RemoveAt(_index);
        }
        if (_index < handPlayList.Count)
        {
            handPlayList.RemoveAt(_index);
        }
        if (toolUIController != null && toolUIController.selectIndex >= deckSystem.toolHand.Count)
        {
            toolUIController.selectIndex = Mathf.Max(0, deckSystem.toolHand.Count - 1);
        }
    }

    // トラッシュをハンドへ
    public void TrashToHand(int _index)
    {
        if (deckSystem == null || _index < 0 || _index >= deckSystem.toolTrash.Count)
        {
            return;
        }
        deckSystem.ToolMove(deckSystem.toolTrash, _index, deckSystem.toolHand);
        if (toolUIController != null)
        {
            toolUIController.TrashToHand(_index);
        }

        handCostList.Add(false);
        handPlayList.Add(false);
    }

    // トラッシュをデッキに戻す
    void TrashRefresh()
    {
        deckSystem.TrashRefresh();
        toolUIController.TrashRefresh();
    }

    public List<ToolTag> GetDeckData()
    {
        return deckSystem.toolDeck;
    }

    public List<ToolTag> GetHandData()
    {
        return deckSystem.toolHand;
    }

    public List<ToolTag> GetTrashData()
    {
        return deckSystem.toolTrash;
    }
}
