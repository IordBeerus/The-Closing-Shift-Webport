Shader "Hidden/Colorful/Chromatic Aberration" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Refraction ("Refraction Index (RGB)", Vector) = (1,1.005,1.01,0)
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
			float4 _Refraction;
			float4 frag (v2f_img i) : SV_Target {
				float2 d = i.uv - 0.5;
				half r = tex2D(_MainTex, 0.5 + d * _Refraction.x).r;
				half4 g = tex2D(_MainTex, 0.5 + d * _Refraction.y);
				half b = tex2D(_MainTex, 0.5 + d * _Refraction.z).b;
				return half4(r, g.g, b, g.a);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			float4 _Refraction;
			float4 frag (v2f_img i) : SV_Target {
				float2 d = i.uv - 0.5;
				half r = tex2D(_MainTex, 0.5 + d * _Refraction.x).r;
				half4 g = tex2D(_MainTex, 0.5 + d * _Refraction.y);
				half b = tex2D(_MainTex, 0.5 + d * _Refraction.z).b;
				return half4(r, g.g, b, g.a);
			}
			ENDCG
		}
	}
	Fallback Off
}
