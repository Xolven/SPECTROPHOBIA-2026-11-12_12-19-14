using UnityEngine;
using UnityEngine.SceneManagement;

public class titlescreeept : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void start()
    {
        SceneManager.LoadScene("CREDITS");
    }

    // Update is called once per frame
    public void stop ()
    {
        Application.Quit();
    }
}
