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
        _Sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
        if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 1)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = sharded1;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 2) 
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = sharded2;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 3)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = sharded3;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 4)
        {
            gameObject.GetComponent<SpriteRenderer>().sprite = sharded4;
        }
        
    }
}
