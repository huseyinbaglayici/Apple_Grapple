Shader "Game/SwayingTile"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        [PerRendererData] _TileOrigin ("Tile Origin", Vector) = (0, 0, 0, 0)
        [PerRendererData] _TileSize ("Tile Size", Float) = 1
        _SwayTexels ("Sway Amount (texels)", Float) = 3
        _SwaySpeed ("Sway Speed", Float) = 2.5
        _SwaySpread ("Sway Spread", Float) = 0.6
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" "CanUseSpriteAtlas" = "True" }

        Cull Off
        Lighting Off
        ZWrite Off
        Blend One OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma target 2.0
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            float4 _MainTex_TexelSize;
            float2 _TileOrigin;
            float _TileSize;
            float _SwayTexels;
            float _SwaySpeed;
            float _SwaySpread;

            struct TileV2F
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 cell : TEXCOORD1;
            };

            TileV2F Vert(appdata_t v)
            {
                float3 world = mul(unity_ObjectToWorld, float4(v.vertex.xyz, 1)).xyz;

                TileV2F o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.color = v.color * _Color * _RendererColor;
                o.texcoord = v.texcoord;
                o.cell = (world.xy - _TileOrigin) / _TileSize;
                return o;
            }

            fixed4 Frag(TileV2F i) : SV_Target
            {
                float2 local = frac(i.cell);
                float2 tile = floor(i.cell);
                float weight = sin(local.x * UNITY_PI) * sin(local.y * UNITY_PI) * local.y;
                float wave = sin(_Time.y * _SwaySpeed + (tile.x + tile.y * 0.5) * _SwaySpread);
                float2 uv = i.texcoord - float2(wave * weight * _SwayTexels * _MainTex_TexelSize.x, 0);

                fixed4 c = SampleSpriteTexture(uv) * i.color;
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
