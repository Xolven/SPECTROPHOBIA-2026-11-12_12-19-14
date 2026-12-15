using UnityEngine;

public class PortalSprite : MonoBehaviour
{
    [SerializeField] Sprite _Sprite;
    [SerializeField] Sprite sharded1;
    [SerializeField] Sprite sharded2;
    [SerializeField] Sprite sharded3;
    [SerializeField] Sprite sharded4;
    void Update()
    {
        gameObject.GetComponent<SpriteRenderer>().sprite = _Sprite;
        if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 1)
        {
            _Sprite = sharded1;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 2) 
        {
            _Sprite = sharded2;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 3)
        {
            _Sprite = sharded3;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 4)
        {
            _Sprite = sharded4;
        }
    }
}
