using UnityEngine;
using Reusable.HologramImpact2D;
public class HologramImpactExample : MonoBehaviour
{
    [SerializeField] WallHologramImpact2D wall;
    [ContextMenu("Emit at left edge")]
    void EmitExample()
    {
        if (!Application.isPlaying || wall == null) return;
        var box = wall.GetComponent<BoxCollider2D>();
        Vector3 p = wall.transform.TransformPoint(box.offset + Vector2.left * box.size.x * .5f);
        Vector3 n = wall.transform.TransformDirection(Vector3.right);
        wall.Emit(new Vector2(p.x,p.y),new Vector2(n.x,n.y),4f);
    }
}
