using System.Collections.Generic;
using UnityEngine;

public class Floor : InteractableObject
{
    [SerializeField] public List<MeshRenderer> visual;
    [SerializeField] public Collider collider;

    public void SetVisual(bool InCuttout)
    {
        if (InCuttout)
        {
            foreach (var item in visual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
            collider.enabled = false;
        }
        else
        {
            foreach (var item in visual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            collider.enabled = true;
        }
    }
}