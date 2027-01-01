using UnityEngine;

public abstract class Item : InteractableObject
{
    [SerializeField] public string name = "";
    [SerializeField] public Sprite sprite;
    [SerializeField] public int index;
    [SerializeField] public int baseValue;

    public Collider collider;

    private void Awake()
    {
        collider = GetComponentInChildren<Collider>();
    }
}