using System.Collections.Generic;
using UnityEngine;

public class Wall : InteractableObject
{
    [SerializeField] public List<MeshRenderer> defaultVisual;
    [SerializeField] public List<MeshRenderer> cuttoutVisual;

    [SerializeField] public bool isHeightCuttout = false;
    [SerializeField] public bool isWallCuttout = false;

    public virtual void ExecuteAction(CharacterBehaviour InBehaviour)
    {

    }

    public void SetVisual(bool InCuttout, bool InEnableVisual)
    {
        if (InEnableVisual)
        {
            foreach (var item in defaultVisual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
            foreach (var item in cuttoutVisual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
            return;
        }

        if (InCuttout)
        {
            foreach (var item in defaultVisual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
            foreach (var item in cuttoutVisual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
        }
        else
        {
            foreach (var item in defaultVisual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            }
            foreach (var item in cuttoutVisual)
            {
                item.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
            }
        }
    }
}