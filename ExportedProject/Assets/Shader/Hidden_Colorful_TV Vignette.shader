Shader "Hidden/Colorful/TV Vignette" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Params ("Size (X) Offset (Y)", Vector) = (0,0,0,0)
	}
	// Rebuilt image effect. Missing passes are safe pass-throughs.
	SubShader {
		Cull Off ZWrite Off ZTest Always
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			float4 _Params;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				float2 u = i.uv * (1 - i.uv);
				half v = pow(saturate(u.x * u.y * _Params.x), max(_Params.y, 0.0001));
				c.rgb *= v;
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
