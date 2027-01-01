using UnityEngine;

public abstract class Item : InteractableObject
{
    [SerializeField] public string name = "";
    [SerializeField] public Sprite sprite;
    private Collider collider;

    [SerializeField] public int baseValue;

    private void Awake()
    {
        collider = GetComponentInChildren<Collider>();
    }
    public virtual void GrabItem()
    {

    }
}