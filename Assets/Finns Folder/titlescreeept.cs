using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class titlescreeept : MonoBehaviour
{
    public void start()
    {
        StartCoroutine(startCoroutine());
    }

    public IEnumerator startCoroutine()
    {
        yield return new WaitForSeconds(4);

        SceneManager.LoadScene("Amayas");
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
