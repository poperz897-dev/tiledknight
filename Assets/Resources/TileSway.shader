// Like TileKnight/Blades, but the tips of standing grass move gently in the wind.
Shader "TileKnight/Sway"
{
    Properties { _MainTex ("Texture", 2D) = "white" {} _Sway ("Sway (tiles)", Float) = 0.05 }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Blend SrcAlpha OneMinusSrcAlpha
        ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };
            struct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; };

            sampler2D _MainTex;
            float _Sway;

            v2f vert(appdata v)
            {
                v2f o;
                // Vertex alpha says how far a corner may move: 0 at the foot, 1 at the tip.
                float4 world = mul(unity_ObjectToWorld, v.vertex);
                float wave = sin(_Time.y * 1.6 + world.x * 0.15 + world.z * 0.55)
                           + 0.35 * sin(_Time.y * 3.1 + world.z * 1.3);
                world.x += wave * _Sway * v.color.a;
                o.vertex = mul(UNITY_MATRIX_VP, world);
                o.color = fixed4(v.color.rgb, 1);
                o.uv = v.uv;
                return o;
            }

            fixed4 frag(v2f i) : SV_Target { return tex2D(_MainTex, i.uv) * i.color; }
            ENDCG
        }
    }
}
