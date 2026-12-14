using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public void RetryButton()
    {
        SceneManager.LoadScene("Knyves test scene");
    }

    public void QuitButton()
    {
        Application.Quit();
    }

}
