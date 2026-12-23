Shader "Reusable/HologramHalfEllipse"
{
    Properties
    {
        _Tint ("Tint", Color) = (0.086,0.525,0.733,0.9)
        _Center ("Local hit", Vector) = (0,0,0,0)
        _Inward ("Local inward normal", Vector) = (1,0,0,0)
        _Radii ("Normal / tangent radii", Vector) = (0.25,0.5,0,0)
        _ImpactAlpha ("Alpha", Range(0,1)) = 1
        _GridSize ("Grid spacing", Float) = 0.15
        _LineWidth ("Line fraction", Range(0.001,0.45)) = 0.045
        _Softness ("Falloff softness", Range(0.001,1)) = 0.6
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Cull Off ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.0
            #include "UnityCG.cginc"
            struct appdata { float4 vertex:POSITION; };
            struct v2f { float4 pos:SV_POSITION; float2 local:TEXCOORD0; };
            float4 _Tint,_Center,_Inward,_Radii;
            float _ImpactAlpha,_GridSize,_LineWidth,_Softness;
            v2f vert(appdata v) { v2f o; o.pos=UnityObjectToClipPos(v.vertex);o.local=v.vertex.xy;return o; }
            fixed4 frag(v2f i):SV_Target
            {
                if (_Radii.x<=0 || _Radii.y<=0 || _ImpactAlpha<=0) discard;
                float2 n=normalize(_Inward.xy);
                float2 t=float2(-n.y,n.x),d=i.local-_Center.xy;
                float dn=dot(d,n),dt=dot(d,t);
                if(dn<0) discard;
                float dist=length(float2(dn/_Radii.x,dt/_Radii.y));
                if(dist>=1) discard;
                float mask=1-smoothstep(1-clamp(_Softness,0.001,1),1,dist);
                float2 q=i.local/max(_GridSize,0.001);
                float2 aa=max(fwidth(q),1e-5);
                float2 g=abs(frac(q+0.5)-0.5);
                float2 lines=1-smoothstep(_LineWidth,_LineWidth+aa,g);
                float grid=max(lines.x,lines.y);
                return fixed4(_Tint.rgb,saturate(_Tint.a*mask*_ImpactAlpha*grid));
            }
            ENDCG
        }
    }
}
