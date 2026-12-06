Shader "Hidden/Colorful/Brightness Contrast Gamma" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_BCG ("Brightness (X) Contrast (Y) Gamma (Z)", Vector) = (0,1,1,1)
		_Coeffs ("Contrast coeffs (RGB)", Vector) = (0.5,0.5,0.5,1)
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
			half4 _BCG, _Coeffs;
			float4 frag (v2f_img i) : SV_Target {
				half4 c = tex2D(_MainTex, i.uv);
				#ifndef UNITY_COLORSPACE_GAMMA
				c.rgb = LinearToGammaSpace(max(c.rgb, 0));
				#endif
				c.rgb *= _BCG.x;
				c.rgb = (c.rgb - _Coeffs.rgb) * _BCG.y + _Coeffs.rgb;
				c.rgb = pow(saturate(c.rgb), _BCG.z);
				#ifndef UNITY_COLORSPACE_GAMMA
				c.rgb = GammaToLinearSpace(c.rgb);
				#endif
				return c;
			}
			ENDCG
		}
	}
	Fallback Off
}
