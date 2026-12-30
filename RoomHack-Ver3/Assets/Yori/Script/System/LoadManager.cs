using UnityEngine;
using UnityEngine.SceneManagement;
using Zenject;

public class LoadManager : MonoBehaviour
{
    [Inject]
    IGetPlayerDie onDead;

    private System.Action onPlayerDie;

    public void Start()
    {
        if (onDead != null)
        {
            onPlayerDie = () => { SceneManager.LoadScene("GameOverDemoScene"); };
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
