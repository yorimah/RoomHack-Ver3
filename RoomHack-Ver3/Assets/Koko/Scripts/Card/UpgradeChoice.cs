using UnityEngine;
using UnityEngine.SceneManagement;

public class UpgradeChoice : MonoBehaviour
{
    ICardType nowCard;

    // シーン名
    [SerializeField]
    string[] nextScene;

    bool nextSceneFrag = false;
    bool isLoading = false;
    float timer;
    [SerializeField]
    float changeTime = 1;
    PlayerSaveData data;
    [SerializeField, Header("upgradeData")]
    UpGradeCardData upGradeCardData;
    // 重みの総和（初期化時に計算される）
    private float _totalWeight;
    private float[] _weights;
    private void Start()
    {
        if (SaveManager.Instance == null)
        {
            return;
        }
        data = SaveManager.Instance.Load();
        if (data == null || upGradeCardData == null || upGradeCardData.upGradeCardList == null || upGradeCardData.upGradeCardList.Count == 0)
        {
            return;
        }

        _weights = new float[upGradeCardData.upGradeCardList.Count];
        _totalWeight = 0f;

        for (int i = 0; i < upGradeCardData.upGradeCardList.Count; i++)
        {
            int level = upGradeCardData.upGradeCardList[i].CardLevel;
            float weight = 0f;
            // ステージがすすむごとに出る重みを変える。
            if (data.score_Stage <= 5)
            {
                if (level == 1) weight = 20f;
                else if (level == 2) weight = 5f;
            }
            else if (data.score_Stage <= 10)
            {
                if (level == 1) weight = 20f;
                else if (level == 2) weight = 20f;
                else if (level == 3) weight = 10f;
            }
            else
            {
                if (level == 2) weight = 10f;
                else if (level == 3) weight = 20f;
            }
            _weights[i] = weight;
            _totalWeight += weight;
        }

        float x = -5;

        for (int i = 0; i < 3; i++)
        {
            int chosen = Choose();
            GameObject cardObj = Instantiate(upGradeCardData.upGradeCardList[chosen].cardType, new Vector3(x, 0, 0), Quaternion.identity);
            if (cardObj.TryGetComponent<ICardType>(out var card))
            {
                card.cardLevel = upGradeCardData.upGradeCardList[chosen].CardLevel;
                card.cardWeight = (int)_weights[chosen];
            }
            x += 5;
        }
    }
    public int Choose()
    {
        if (_weights == null || _weights.Length == 0)
        {
            return 0;
        }
        if (_totalWeight <= 0f)
        {
            return Random.Range(0, _weights.Length);
        }

        // 0～重みの総和の範囲の乱数値取得
        float randomPoint = Random.Range(0, _totalWeight);

        // 乱数値が属する要素を先頭から順に選択
        float currentWeight = 0f;
        for (int i = 0; i < _weights.Length; i++)
        {
            currentWeight += _weights[i];
            if (randomPoint < currentWeight)
            {
                return i;
            }
        }

        return _weights.Length - 1;
    }
    private void Update()
    {
#if UNITY_EDITOR
        // デバッグ用
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
#endif
        // カード取得したかどうか
        if (nextSceneFrag)
        {
            if (isLoading)
            {
                return;
            }
            timer += Time.deltaTime;
            if (timer > changeTime && nextScene != null && nextScene.Length > 0)
            {
                int rand = Random.Range(0, nextScene.Length);
                if (!string.IsNullOrEmpty(nextScene[rand]))
                {
                    isLoading = true;
                    SceneManager.LoadScene(nextScene[rand]);
                }
            }
        }
        else if (Camera.main != null && Input.GetMouseButtonDown(0))
        {
            if (nextScene == null || nextScene.Length == 0)
            {
                Debug.LogError("UpgradeChoice: 遷移先シーンが設定されていません。");
                return;
            }
            // カード取得してないならマウスポジションにレイ投擲
            foreach (RaycastHit2D hit in Physics2D.RaycastAll(MousePos(), Vector2.zero))
            {
                if (hit.collider != null && hit.collider.TryGetComponent<ICardType>(out nowCard))
                {
                    if (data != null && SaveManager.Instance != null)
                    {
                        data.score_Stage++;
                        data = nowCard.Choiced(data);
                        SaveManager.Instance.Save(data);
                    }
                    nextSceneFrag = true;
                    break;
                }
            }
        }
    }


    private Vector3 MousePos()
    {
        return Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10));
    }
}
