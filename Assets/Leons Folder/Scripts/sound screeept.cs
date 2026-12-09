using UnityEngine;

public class soundscreeept : MonoBehaviour
{
    [SerializeField] private AudioClip jump;

    [SerializeField] private AudioClip walk;

    [SerializeField] private AudioSource audiom;

    public static soundscreeept Instance;

    private void Awake()
    {
        if (Instance == null)

        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        else
        {
            Destroy(gameObject);
        }
    }



    public void pjump()
        {
        audiom.PlayOneShot(jump);
        }

    public void pwalk()
    {
        audiom.PlayOneShot(walk);
    }
}
