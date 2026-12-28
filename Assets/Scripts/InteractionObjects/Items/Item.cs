using UnityEngine;

public abstract class Item : InteractableObject
{
    [SerializeField] public string name = "";
    private Collider collider;
    private void Awake()
    {
        collider = GetComponentInChildren<Collider>();
    }
    public virtual void GrabItem()
    {

    }
}