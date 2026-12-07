using System;
using UnityEngine;

public class Shards : MonoBehaviour
{
    [SerializeField] private GameObject ThisShard;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            selfdestrucion();
        }
    }
    private void selfdestrucion()
        {
        Destroy(gameObject);
    }

}
