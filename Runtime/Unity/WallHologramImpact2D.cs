using UnityEngine;
namespace Reusable.HologramImpact2D
{
    /// <summary>挂在矩形 BoxCollider2D 上，拥有并释放自己创建的视觉池。</summary>
    /// <remarks>Place on a rectangular BoxCollider2D wall. Pool owns only generated visual children.</remarks>
    [RequireComponent(typeof(BoxCollider2D))]
    public sealed class WallHologramImpact2D : MonoBehaviour
    {
        [SerializeField] private Shader impactShader;
        [SerializeField,Min(1)] private int poolSize=16;
        [SerializeField] private bool listenToCollisions=true;
        [SerializeField] private bool useUnscaledTime;
        [SerializeField] private string sortingLayer="Default";
        [SerializeField] private int sortingOrder=5;
        [SerializeField] private Color tint=new Color(.086f,.525f,.733f,.9f);
        [SerializeField,Min(.001f)] private float gridSpacing=.15f;
        [SerializeField,Range(.001f,.45f)] private float lineWidth=.045f;
        [SerializeField,Range(.001f,1)] private float softness=.6f;
        [SerializeField,Min(0)] private float grow=.25f,hold=.3f,fade=.7f;
        [SerializeField,Min(0)] private float speedMin=.25f,speedMax=8;
        [SerializeField,Min(.001f)] private float radiusMin=.25f,radiusMax=1.6f,ellipseRatio=2;
        private static readonly int CenterId=Shader.PropertyToID("_Center"), InwardId=Shader.PropertyToID("_Inward"),
            RadiiId=Shader.PropertyToID("_Radii"), AlphaId=Shader.PropertyToID("_ImpactAlpha"),
            ColorId=Shader.PropertyToID("_Tint"), GridId=Shader.PropertyToID("_GridSize"),
            LineId=Shader.PropertyToID("_LineWidth"), SoftId=Shader.PropertyToID("_Softness");
        private sealed class Particle
        {
            internal GameObject Object; internal MeshRenderer Renderer; internal MaterialPropertyBlock Block;
            internal float Started; internal double Speed; internal bool Active;
        }
        private BoxCollider2D wall; private Mesh mesh; private Material material; private Particle[] pool;
        private ImpactProfile profile;
        private float Now=>useUnscaledTime?Time.unscaledTime:Time.time;
        private void Awake()
        {
            wall=GetComponent<BoxCollider2D>();
            if(!impactShader||!impactShader.isSupported||wall.size.x<=0||wall.size.y<=0||
               poolSize<1||poolSize>256||gridSpacing<=0)
            { Debug.LogWarning("Assign the Hologram Half Ellipse shader and valid wall/pool settings.",this);enabled=false;return;}
            try { profile=new ImpactProfile(grow,hold,fade,speedMin,speedMax,radiusMin,radiusMax,ellipseRatio); }
            catch(System.ArgumentException ex){Debug.LogWarning(ex.Message,this);enabled=false;return;}
            material=new Material(impactShader){name="Hologram Impact (runtime)"};
            mesh=new Mesh{name="Wall impact rectangle (runtime)"};
            var c=wall.offset;var h=wall.size*.5f;
            mesh.vertices=new[]{new Vector3(c.x-h.x,c.y-h.y,0),new Vector3(c.x+h.x,c.y-h.y,0),new Vector3(c.x+h.x,c.y+h.y,0),new Vector3(c.x-h.x,c.y+h.y,0)};
            mesh.triangles=new[]{0,1,2,0,2,3};mesh.RecalculateBounds();
            pool=new Particle[poolSize];
            for(int i=0;i<poolSize;i++)
            {
                var obj=new GameObject("HologramImpact-"+i);
                obj.transform.SetParent(transform,false);obj.layer=gameObject.layer;
                obj.AddComponent<MeshFilter>().sharedMesh=mesh;
                var renderer=obj.AddComponent<MeshRenderer>();renderer.sharedMaterial=material;
                renderer.sortingLayerName=sortingLayer;renderer.sortingOrder=sortingOrder;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;renderer.receiveShadows=false;
                obj.SetActive(false);
                pool[i]=new Particle{Object=obj,Renderer=renderer,Block=new MaterialPropertyBlock()};
            }
        }
        /// <summary>在世界位置手动产生局部全息冲击。</summary>
        /// <param name="worldPoint">世界坐标冲击点。</param>
        /// <param name="worldInward">指向墙内部的非零世界方向。</param>
        /// <param name="speed">世界单位每秒，取绝对值。</param>
        /// <returns>成功激活特效为 true；未初始化、禁用或输入非法为 false。</returns>
        /// <remarks>Manually emit at a world position, with world-space inward normal and impact speed.</remarks>
        public bool Emit(Vector2 worldPoint,Vector2 worldInward,float speed)
        {
            if(pool==null||!isActiveAndEnabled||!Finite(worldPoint.x)||!Finite(worldPoint.y)||
                !Finite(worldInward.x)||!Finite(worldInward.y)||!Finite(speed)||
                worldInward.sqrMagnitude<1e-10f)return false;
            var local=transform.InverseTransformPoint(new Vector3(worldPoint.x,worldPoint.y,transform.position.z));
            Vector3 normal3=transform.InverseTransformVector(new Vector3(worldInward.x,worldInward.y,0));
            Vector2 normal=new Vector2(normal3.x,normal3.y);
            if(normal.sqrMagnitude<1e-10f||!Finite(normal.x)||!Finite(normal.y))return false;
            normal.Normalize();
            Particle selected=pool[0];foreach(var p in pool)
            {if(!p.Active){selected=p;break;}if(p.Started<selected.Started)selected=p;}
            selected.Block.Clear();
            selected.Block.SetVector(CenterId,new Vector4(local.x,local.y,0,0));
            selected.Block.SetVector(InwardId,new Vector4(normal.x,normal.y,0,0));
            selected.Block.SetColor(ColorId,tint);selected.Block.SetFloat(GridId,gridSpacing);
            selected.Block.SetFloat(LineId,lineWidth);selected.Block.SetFloat(SoftId,softness);
            selected.Started=Now;selected.Speed=Mathf.Abs(speed);selected.Active=true;
            Apply(selected,0);selected.Object.SetActive(true);return true;
        }
        private bool Apply(Particle p,float elapsed)
        {
            var frame=profile.Evaluate(elapsed,p.Speed);
            p.Block.SetVector(RadiiId,new Vector4((float)frame.NormalRadius,(float)frame.TangentRadius,0,0));
            p.Block.SetFloat(AlphaId,(float)frame.Alpha);p.Renderer.SetPropertyBlock(p.Block);
            return frame.Alive;
        }
        private void Update()
        {
            if(pool==null)return;float now=Now;
            foreach(var p in pool)if(p.Active&&!Apply(p,Mathf.Max(0,now-p.Started))) {p.Active=false;p.Object.SetActive(false);}
        }
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if(!listenToCollisions||collision.contactCount==0||pool==null)return;
            var contact=collision.GetContact(0);
            Vector2 inward=contact.normal;Vector2 center=transform.TransformPoint(wall.offset);
            if(Vector2.Dot(center-contact.point,inward)<0)inward=-inward;
            Emit(contact.point,inward,Mathf.Abs(Vector2.Dot(collision.relativeVelocity,inward)));
        }
        private static bool Finite(float x)=>!float.IsNaN(x)&&!float.IsInfinity(x);
        private void OnDisable(){if(pool!=null)foreach(var p in pool){p.Active=false;if(p.Object)p.Object.SetActive(false);}}
        private void OnDestroy()
        {
            if(pool!=null)foreach(var p in pool)if(p.Object)Destroy(p.Object);
            if(material)Destroy(material);if(mesh)Destroy(mesh);
        }
    }
}
