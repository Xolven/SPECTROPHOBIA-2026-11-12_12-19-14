using UnityEngine;
using UnityEngine.SceneManagement;

public class titlescreeept : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void start()
    {
        SceneManager.LoadScene("");
    }

    public void cred()
    {
        SceneManager.LoadScene("CREDITS");
    }

    public void closecred()
    {
        SceneManager.LoadScene("my tuff title");
    }

    public void opengal()
    {
        SceneManager.LoadScene("artmorelikeFART");
    }

    public void closegal()
    {
        SceneManager.LoadScene("CREDITS");
    }

    // Update is called once per frame
    public void Stop()
    {
        Application.Quit();
        Debug.Log("6767");
    }
}
