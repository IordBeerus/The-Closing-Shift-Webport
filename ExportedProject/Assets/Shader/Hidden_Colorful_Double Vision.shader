Shader "Hidden/Colorful/Double Vision" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Displace ("Displace", Vector) = (0.7,0,0,0)
		_Amount ("Amount", Range(0, 1)) = 1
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
			float4 _Displace; half _Amount;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				half4 d = (tex2D(_MainTex, i.uv + _Displace.xy) + tex2D(_MainTex, i.uv - _Displace.xy)) * 0.5;
				return lerp(c, d, _Amount);
			}
			ENDCG
		}
	}
	Fallback Off
}
