Shader "Hidden/CameraBloodEffect" {
	Properties {
		_MainTex ("Texture", 2D) = "white" {}
		_BloodTex ("Blood Texture", 2D) = "white" {}
		_BloodBump ("Blood Normal", 2D) = "bump" {}
		_Distortion ("Blood Distortion", Range(0, 2)) = 1
		_BloodAmount ("Blood Amount", Range(0, 1)) = 0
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
			sampler2D _BloodTex, _BloodBump;
			half _Distortion, _BloodAmount;
			float4 frag (v2f_img i) : SV_Target {
				if (_BloodAmount <= 0.001) return tex2D(_MainTex, i.uv);
				half4 blood = tex2D(_BloodTex, i.uv);
				half mask = saturate((blood.a - (1 - _BloodAmount)) * 4);
				half2 n = UnpackNormal(tex2D(_BloodBump, i.uv)).xy;
				half4 c = tex2D(_MainTex, i.uv + n * _Distortion * 0.03 * mask);
				c.rgb = lerp(c.rgb, c.rgb * blood.rgb * 1.2, mask);
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
