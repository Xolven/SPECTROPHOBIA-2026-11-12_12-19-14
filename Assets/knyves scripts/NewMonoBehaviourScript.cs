using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public void RetryButton()
    {
        SceneManager.LoadScene("Amayas");
    }

    public void QuitButton()
    {
        Application.Quit();
    }

}
