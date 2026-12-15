using Unity.VisualScripting;
using UnityEngine;

public class PortalSpireChanger : MonoBehaviour
{
    [SerializeField] Sprite Portal1;
    [SerializeField] Sprite Portal2;
    [SerializeField] Sprite Portal3;
    [SerializeField] Sprite Portal4;
    

    private Sprite TestPortalSprite;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Stairs"))
        {

        }
    }
}
