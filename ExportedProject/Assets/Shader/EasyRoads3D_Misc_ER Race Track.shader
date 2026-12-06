Shader "EasyRoads3D/Misc/ER Race Track" {
	Properties {
		[Header(Road 1)] _MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_BumpMap ("Normal", 2D) = "bump" {}
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		_detail ("Racing Line", 2D) = "gray" {}
		_GlossinessTex ("Smoothness Tex", 2D) = "gray" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Threshold ("Blend Threshold", Range(0.001, 1)) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _detail;
		half4 _Color; half _Metallic, _Glossiness;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			c.rgb *= tex2D(_detail, IN.uv_MainTex * 8).rgb * 2;
			o.Albedo = c.rgb; o.Alpha = c.a;
			o.Metallic = _Metallic; o.Smoothness = _Glossiness;
			o.Normal = UnpackNormal(tex2D(_BumpMap, IN.uv_MainTex));
		}
		ENDCG
	}
	Fallback "Diffuse"
}
