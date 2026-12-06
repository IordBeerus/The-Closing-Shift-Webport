Shader "Hidden/Colorful/Channel Mixer" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_Red ("Red Channel", Vector) = (1,0,0,1)
		_Green ("Green Channel", Vector) = (0,1,0,1)
		_Blue ("Blue Channel", Vector) = (0,0,1,1)
		_Constant ("Constant", Vector) = (0,0,0,1)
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
			half4 _Red, _Green, _Blue, _Constant;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				half3 o = half3(dot(c.rgb, half3(_Red.x, _Green.x, _Blue.x)), dot(c.rgb, half3(_Red.y, _Green.y, _Blue.y)), dot(c.rgb, half3(_Red.z, _Green.z, _Blue.z)));
				return half4(o + _Constant.rgb, c.a);
			}
			ENDCG
		}
	}
	Fallback Off
}
