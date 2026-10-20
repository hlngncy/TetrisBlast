using UnityEngine;
using UnityEngine.UI;

// One texture and one UI mesh for the whole effect pool. No raycaster is needed.
public sealed class BurstGraphic : MaskableGraphic
{
    public ClearBurst Owner { get; set; }
    public Texture Atlas { get; set; }
    public override Texture mainTexture => Atlas != null ? Atlas : Texture2D.whiteTexture;
    protected override void OnPopulateMesh(VertexHelper vh)
    {
        vh.Clear();
        if (Owner != null) Owner.PopulateMesh(vh);
    }
}
