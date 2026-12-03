Shader "Game/UnitSprite"
{
    Properties
    {
        [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
        _Color ("Tint", Color) = (1, 1, 1, 1)
        [HideInInspector] _RendererColor ("RendererColor", Color) = (1, 1, 1, 1)
        [HideInInspector] _Flip ("Flip", Vector) = (1, 1, 1, 1)
        [PerRendererData] _AlphaTex ("External Alpha", 2D) = "white" {}
        [PerRendererData] _EnableExternalAlpha ("Enable External Alpha", Float) = 0
        [PerRendererData] _Flash ("Flash", Range(0, 1)) = 0
        [PerRendererData] _Dissolve ("Dissolve", Range(0, 1)) = 0
        _FlashColor ("Flash Color", Color) = (1, 1, 1, 1)
        _DissolveEdgeColor ("Dissolve Edge Color", Color) = (1, 0.75, 0.3, 1)
        _DissolveEdgeWidth ("Dissolve Edge Width", Range(0, 0.3)) = 0.1
        _DissolveNoiseTexels ("Dissolve Noise Size (texels)", Float) = 14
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
            #pragma vertex SpriteVert
            #pragma fragment Frag
            #pragma target 2.0
            #pragma multi_compile_local _ PIXELSNAP_ON
            #pragma multi_compile _ ETC1_EXTERNAL_ALPHA
            #include "UnitySprites.cginc"

            float4 _MainTex_TexelSize;
            float _Flash;
            float _Dissolve;
            fixed4 _FlashColor;
            fixed4 _DissolveEdgeColor;
            float _DissolveEdgeWidth;
            float _DissolveNoiseTexels;

            float Hash(float2 p)
            {
                return frac(sin(dot(p, float2(127.1, 311.7))) * 43758.5453);
            }

            float ValueNoise(float2 p)
            {
                float2 cell = floor(p);
                float2 f = frac(p);
                f = f * f * (3 - 2 * f);
                float bottom = lerp(Hash(cell), Hash(cell + float2(1, 0)), f.x);
                float top = lerp(Hash(cell + float2(0, 1)), Hash(cell + float2(1, 1)), f.x);
                return lerp(bottom, top, f.y);
            }

            fixed4 Frag(v2f i) : SV_Target
            {
                fixed4 c = SampleSpriteTexture(i.texcoord) * i.color;
                c.rgb = lerp(c.rgb, _FlashColor.rgb, _Flash);

                float noise = ValueNoise(i.texcoord * _MainTex_TexelSize.zw / _DissolveNoiseTexels);
                float remaining = noise - _Dissolve * (1 + _DissolveEdgeWidth);
                clip(remaining);
                float edge = step(remaining, _DissolveEdgeWidth) * step(0.001, _Dissolve);
                c.rgb = lerp(c.rgb, _DissolveEdgeColor.rgb, edge);

                c.rgb *= c.a;
                return c;
            }
            ENDCG
        }
    }
}
