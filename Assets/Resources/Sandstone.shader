Shader "Shahanshah/Sandstone" {
    SubShader {
        Tags { "RenderType"="Opaque" }
        Pass {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Painted { float4 vertex : SV_POSITION; fixed4 tint : COLOR; };
            Painted vert(appdata_full v) {
                Painted o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.tint = v.color;
                return o;
            }
            fixed4 frag(Painted i) : SV_Target { return i.tint; }
            ENDCG
        }
    }
}
