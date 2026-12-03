Shader "Game/BubbleSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        _WobbleAmount ("Wobble Amount (world units)", Float) = 0.06
        _WobbleSpeed ("Wobble Speed", Float) = 3
        _WobbleFrequency ("Wobble Frequency", Float) = 2
        _Iridescence ("Iridescence", Range(0, 1)) = 0.35
        _HueSpeed ("Hue Speed", Float) = 0.25
        _HueSpread ("Hue Spread", Float) = 0.15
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

            float _WobbleAmount;
            float _WobbleSpeed;
            float _WobbleFrequency;
            float _Iridescence;
            float _HueSpeed;
            float _HueSpread;

            struct BubbleV2F
            {
                float4 vertex : SV_POSITION;
                fixed4 color : COLOR;
                float2 texcoord : TEXCOORD0;
                float2 world : TEXCOORD1;
            };

            BubbleV2F Vert(appdata_t v)
            {
                float3 world = mul(unity_ObjectToWorld, UnityFlipSprite(v.vertex.xyz, _Flip)).xyz;
                float time = _Time.y * _WobbleSpeed;
                world.x += sin(time + world.y * _WobbleFrequency) * _WobbleAmount;
                world.y += cos(time * 1.3 + world.x * _WobbleFrequency) * _WobbleAmount;

                BubbleV2F o;
                o.vertex = mul(UNITY_MATRIX_VP, float4(world, 1));
                o.color = v.color * _Color * _RendererColor;
                o.texcoord = v.texcoord;
                o.world = world.xy;
                return o;
            }

            fixed4 Frag(BubbleV2F i) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(i.texcoord) * i.color;
                float hue = frac((i.world.x + i.world.y * 0.7) * _HueSpread + _Time.y * _HueSpeed);
                float3 rainbow = saturate(abs(frac(hue + float3(0, 2.0 / 3, 1.0 / 3)) * 6 - 3) - 1);
                c.rgb *= lerp(1, rainbow, _Iridescence);
                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
