using UnityEngine;
using UnityEngine.UI;
using Zenject;
public class GunDataView : MonoBehaviour
{
    [Inject]
    IGetGunData getGunData;

    Text text;

    [Inject]
    IHaveGun haveGun;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        text = gameObject.GetComponent<Text>();
        if (text == null || getGunData == null || haveGun == null)
        {
            return;
        }

        var data = getGunData.GetGunData(haveGun.GunName);
        if (data != null)
        {
            text.text = "GunName " + data.GunName;
        }
    }
}
