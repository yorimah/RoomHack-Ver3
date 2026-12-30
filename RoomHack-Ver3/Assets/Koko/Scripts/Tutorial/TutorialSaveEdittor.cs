using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class TutorialSaveEdittor : MonoBehaviour
{
    [SerializeField]
    List<int> loadDeck = new List<int>();

    [SerializeField]
    GunName loadGun;

    [SerializeField]
    string loadScene;

    void Start()
    {
        if (SaveManager.Instance == null)
        {
            return;
        }

        PlayerSaveData playerSave = SaveManager.Instance.Load();
        if (playerSave == null)
        {
            return;
        }

        playerSave.deckList = new List<int>(loadDeck);
        playerSave.gunName = loadGun;

        SaveManager.Instance.Save(playerSave);

        if (!string.IsNullOrEmpty(loadScene))
        {
            SceneManager.LoadScene(loadScene);
        }
    }
}
