Shader "EasyRoads3D/Rock Blend" {
	Properties {
		[Header(Main texture)] _MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_BumpMap ("Normal", 2D) = "bump" {}
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		[Space] [Header(UV 4)] _SecondTex ("Albedo", 2D) = "white" {}
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _SecondTex;
		half4 _Color;
		half _Metallic, _Glossiness;
		struct Input { float2 uv_MainTex; float2 uv_SecondTex; float3 worldNormal; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 a = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			half4 b = tex2D(_SecondTex, IN.uv_SecondTex);
			half k = saturate((IN.worldNormal.y - 0.6) * 4);
			o.Albedo = lerp(a.rgb, b.rgb, k); o.Alpha = 1;
			o.Metallic = _Metallic; o.Smoothness = _Glossiness;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
