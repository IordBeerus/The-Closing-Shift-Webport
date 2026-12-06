Shader "Hidden/Colorful/Letterbox" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_FillColor ("Color (RGB) Opacity (A)", Vector) = (0,0,0,1)
		_Offsets ("Top/Left (X) Bottom/Right (Y)", Vector) = (0,0,0,0)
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
			half4 _FillColor; float4 _Offsets;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				return (i.uv.y < _Offsets.x || i.uv.y > _Offsets.y) ? _FillColor : c;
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
			half4 _FillColor; float4 _Offsets;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				return (i.uv.x < _Offsets.x || i.uv.x > _Offsets.y) ? _FillColor : c;
			}
			ENDCG
		}
	}
	Fallback Off
}
