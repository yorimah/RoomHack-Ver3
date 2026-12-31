using UnityEngine;
using UnityEngine.UI;
using Zenject;
public class MoneyView : MonoBehaviour
{
    [Inject]
    IGetMoneyNum getMoneyNum;

    private int money = 0;

    [SerializeField, Header("残金を表示するテキスト")]
    private Text moneyText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (moneyText == null)
        {
            moneyText = GetComponent<Text>();
        }
        if (getMoneyNum != null)
        {
            money = getMoneyNum.GetMoneyNum();
        }
        if (moneyText != null)
        {
            moneyText.text = "Money : " + money;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (getMoneyNum == null || moneyText == null)
        {
            return;
        }
        int currentMoney = getMoneyNum.GetMoneyNum();
        if (money != currentMoney)
        {
            money = currentMoney;
            moneyText.text = "Money : " + money;
        }
    }
}
