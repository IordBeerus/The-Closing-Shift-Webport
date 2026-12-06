Shader "EasyRoads3D/ER Retaining Wall Blend" {
	Properties {
		[Space] [Header(Road Edge)] [Space] _MainTex ("Albedo", 2D) = "white" {}
		_Color0 ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic (R) AO (G) Smoothness (A)", 2D) = "gray" {}
		_MainMetallicPower4 ("Metallic Power", Range(0, 2)) = 0
		_MainSmoothnessPower4 ("Smoothness Power", Range(0, 2)) = 1
		_OcclusionStrength4 ("Ambient Occlusion Power", Range(0, 2)) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpScale1 ("Normal Map Scale", Range(0, 4)) = 1
		[Space] [Header(Wall)] [Space] _Albedo ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_MetallicGlossMap2 ("Metallic (R) AO (G) Smoothness (A)", 2D) = "gray" {}
		_MainMetallicPower5 ("Metallic Power", Range(0, 2)) = 0
		_MainSmoothnessPower5 ("Smoothness Power", Range(0, 2)) = 1
		_OcclusionStrength5 ("Ambient Occlusion Power", Range(0, 2)) = 1
		_BumpMap2 ("Normal Map", 2D) = "bump" {}
		_DetailNormalMapScale1 ("Normal Map Scale", Range(0, 4)) = 1
		[Space] [Header(Road Edge Wall Blend Threshold)] [Space] _Threshold ("", Range(0.1, 1)) = 0.5
		[Space] [HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _Metallic, _BumpMap;
		half4 _Color0;
		half _MainMetallicPower4, _MainSmoothnessPower4, _OcclusionStrength4, _BumpScale1;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color0;
			half4 m = tex2D(_Metallic, IN.uv_MainTex);
			o.Albedo = c.rgb;
			o.Alpha = c.a;
			o.Metallic = saturate(m.r * _MainMetallicPower4);
			o.Smoothness = saturate(m.a * _MainSmoothnessPower4);
			o.Occlusion = lerp(1, m.g, saturate(_OcclusionStrength4));
			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale1);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
