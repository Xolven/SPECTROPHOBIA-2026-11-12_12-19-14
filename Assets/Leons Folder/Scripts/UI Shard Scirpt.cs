using UnityEngine;
using UnityEngine.UI;

public class UIShardScirpt : MonoBehaviour
{
    [SerializeField] Image _Sprite;
    [SerializeField] Sprite sharded1;
    [SerializeField] Sprite sharded2;
    [SerializeField] Sprite sharded3;
    [SerializeField] Sprite sharded4;
    void Update()
    {
        if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 1)
        {
            gameObject.GetComponent<Image>().sprite = sharded1;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 2)
        {
            gameObject.GetComponent<Image>().sprite = sharded2;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 3)
        {
            gameObject.GetComponent<Image>().sprite = sharded3;
        }
        else if (FindAnyObjectByType<PlatformerMovement>().ShardCount == 4)
        {
            gameObject.GetComponent<Image>().sprite = sharded4;
        }

    }
}
