
using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleSceneManager : MonoBehaviour
{
    [SerializeField]
    GameObject[] TitleText;

    bool sequenceEnd = false;

    float timer = 0;
    [SerializeField]
    private string[] nextScene;
    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= 2 && TitleText.Length > 0 && TitleText[0] != null)
        {
            TitleText[0].SetActive(true);
        }

        if (timer >= 3)
        {
            if (TitleText.Length > 1 && TitleText[1] != null)
            {
                TitleText[1].SetActive(true);
            }
            sequenceEnd = true;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (sequenceEnd)
            {
                if (nextScene != null && nextScene.Length > 0)
                {
                    int rand = Random.Range(0, nextScene.Length);
                    SceneManager.LoadScene(nextScene[rand]);
                }
            }
            else
            {
                if (TitleText.Length > 0 && TitleText[0] != null) TitleText[0].SetActive(true);
                if (TitleText.Length > 1 && TitleText[1] != null) TitleText[1].SetActive(true);
                sequenceEnd = true;
            }
        }
    }
}
