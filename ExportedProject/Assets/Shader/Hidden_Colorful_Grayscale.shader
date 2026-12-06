Shader "Hidden/Colorful/Grayscale" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Params ("Luminance (RGB) Amount (A)", Vector) = (0.3,0.59,0.11,1)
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
			half4 _Params;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				c.rgb = lerp(c.rgb, dot(c.rgb, _Params.rgb), _Params.w);
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
