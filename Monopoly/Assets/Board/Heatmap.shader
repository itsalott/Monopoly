Shader "Unlit/Heatmap"
{
    Properties
    {
        _Hot ("Hot", Color) = (1,0,0,1)
        _Norm ("Normal", Color) = (0,1,0,1)
        _Cold ("Cold", Color) = (0,0,1,1)
        
        _Min ("Min", Int) = 0
        _Val ("Value", Int) = 0
        _Max ("Max", Int) = 0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            struct appdata_t
            {
                float4 vert : POSITION;
            };

            struct v2f
            {
                float4 vertex : SV_POSITION;
            };

            int _Min, _Val, _Max;
            fixed4 _Hot, _Norm, _Cold;

            v2f vert (appdata_t v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vert);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                float dec = (float)(_Val - _Min) / (_Max - _Min);
                if (dec < 0.5)
                {
                    return lerp(_Cold, _Norm, dec * 2.0f);
                } else
                {
                    return lerp(_Norm, _Hot, (dec * 2.0f) - 1.0f);
                }
            }
            ENDCG
        }
    }
}
