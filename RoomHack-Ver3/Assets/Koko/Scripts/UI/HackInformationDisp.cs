using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class HackInformationDisp : MonoBehaviour
{
    [SerializeField, Header("要アタッチ")]
    CameraPositionController cameraPositionController;

    [SerializeField, Header("要アタッチ")]
    GeneralUpdateText nameText;

    [SerializeField, Header("要アタッチ")]
    GeneralUpdateText hpText;

    [SerializeField, Header("要アタッチ")]
    GeneralUpdateText nowHackText;

    [SerializeField]
    GeneralUpdateText enemyNumText;

    GameObject target;
    readonly System.Text.StringBuilder hackEventBuilder = new System.Text.StringBuilder();

    [Inject]
    IGetEnemyList getEnemyList;

    private void Update()
    {
        if (getEnemyList != null && enemyNumText != null)
        {
            var enemies = getEnemyList.GetEnemies();
            int enemyNum = 0;
            if (enemies != null)
            {
                for (int i = 0; i < enemies.Count; i++)
                {
                    if (enemies[i] != null && !enemies[i].isDead)
                    {
                        enemyNum++;
                    }
                }
            }
            enemyNumText.inputText = "Enemy:" + enemyNum.ToString();
        }

        if (cameraPositionController != null && cameraPositionController.targetObject != null)
        {
            nameText.gameObject.SetActive(true);
            hpText.gameObject.SetActive(true);
            nowHackText.gameObject.SetActive(true);

            if (target == null)
            {
                target = cameraPositionController.targetObject;
            }

            if (cameraPositionController.targetObject != target)
            {
                target = cameraPositionController.targetObject;
                nameText.DispTextReset();
                hpText.DispTextReset();
                nowHackText.DispTextReset();
            }

            // HP表記
            if (target.TryGetComponent<IDamageable>(out var damageable))
            {
                hpText.inputText = damageable.NowHitPoint.ToString() + " / " + damageable.MaxHitPoint.ToString();
            }
            else
            {
                hpText.inputText = "UnBroken";
            }

            // ハッキング対象の名前表記
            // ハッキング内容表記
            if (target.TryGetComponent<IHackObject>(out var hackObject))
            {
                nameText.inputText = hackObject.HackObjectName;

                hackEventBuilder.Clear();
                if (hackObject.nowHackEvent != null)
                {
                    foreach (var item in hackObject.nowHackEvent)
                    {
                        if (item != null)
                        {
                            hackEventBuilder.Append(item.thisToolTag.ToString());
                            hackEventBuilder.Append('\n');
                        }
                    }
                }
                hackEventBuilder.Append(' ');
                nowHackText.inputText = hackEventBuilder.ToString();
            }

        }
        else
        {
            target = null;
            if (nameText != null) nameText.gameObject.SetActive(false);
            if (hpText != null) hpText.gameObject.SetActive(false);
            if (nowHackText != null) nowHackText.gameObject.SetActive(false);
        }
    }
}
