using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class LoadManager : MonoBehaviour
{
    [Inject]
    IGetPlayerDie onDead;

    private System.Action onPlayerDie;
    private bool isLoading = false;

    public void Start()
    {
        if (onDead != null)
        {
            onPlayerDie = () =>
            {
                if (isLoading) return;
                isLoading = true;
                SceneManager.LoadScene("GameOverDemoScene");
            };
            onDead.PlayerDie += onPlayerDie;
        }
    }

    private void OnDestroy()
    {
        if (onDead != null && onPlayerDie != null)
        {
            onDead.PlayerDie -= onPlayerDie;
        }
    }
}
