using UnityEngine;

public class soundscreeept : MonoBehaviour
{
    [SerializeField] private AudioClip jump;

    [SerializeField] private AudioClip walk;

    [SerializeField] private AudioSource audiom;

    [SerializeField] private AudioClip shard_pickup;

    public static soundscreeept Instance;

    private PlatformerMovement _player;


    private void Awake()
    {
        _player = FindAnyObjectByType<PlatformerMovement>();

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

    private void Update()
    {
        if (_player.IsGrounded() && _player.rb2d.linearVelocityX != 0)
        {
            if (_player.currentFootstepTimer >= 0)
            {
                _player.currentFootstepTimer -= Time.deltaTime;

                if (_player.currentFootstepTimer < 0)
                {
                    _player.currentFootstepTimer = _player.FootstepTimer;
                   pwalk();
                }
            }
        }
        else
        {
            _player.currentFootstepTimer = 0;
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

    public void pcol()
    {
        audiom.PlayOneShot(shard_pickup);
    }

}
