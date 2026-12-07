using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class MeleeHitboxView : MonoBehaviour
{
    public Collider2D HitCollider { get; private set; }

    private void Awake()
    {
        HitCollider = GetComponent<Collider2D>();
        HitCollider.isTrigger = true;
        gameObject.SetActive(false);
    }

    public void FlashVisual()
    {
        gameObject.SetActive(true);
        //I need to create animation for this
    }
}