using UnityEngine;

public abstract class Item : InteractableObject
{
    private Collider collider;
    private void Awake()
    {
        collider = GetComponent<Collider>();
    }
    public virtual void GrabItem()
    {

    }
}