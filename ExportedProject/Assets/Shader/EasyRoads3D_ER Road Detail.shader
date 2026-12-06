Shader "EasyRoads3D/ER Road Detail" {
	Properties {
		[Space] [Header(Main Maps)] [Space] _MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic (R) AO (G) Smoothness (A)", 2D) = "gray" {}
		_MainMetallicPower ("Metallic Power", Range(0, 2)) = 0
		_MainSmoothnessPower ("Smoothness Power", Range(0, 2)) = 1
		_OcclusionStrength ("Ambient Occlusion Power", Range(0, 2)) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpScale (" Normal Map Scale", Range(0, 4)) = 1
		[Space] [Space] [Header(Detail Maps)] [Space] _DetailAlbedoMap ("Albedo", 2D) = "white" {}
		_Color1 ("Color", Vector) = (1,1,1,1)
		_DetailNormalMap ("Normal Map", 2D) = "bump" {}
		_DetailNormalMapScale ("Normal Map Scale", Range(0, 4)) = 1
		[Space] [Space] [Header(Terrain Z Fighting Offset)] [Space] _OffsetFactor ("Offset Factor", Range(0, -10)) = -1
		_OffsetUnit ("Offset Unit", Range(0, -10)) = -1
		[Space] [HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] _texcoord4 ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		Offset [_OffsetFactor], [_OffsetUnit]
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _Metallic, _BumpMap;
		half4 _Color;
		half _MainMetallicPower, _MainSmoothnessPower, _OcclusionStrength, _BumpScale;
		sampler2D _DetailAlbedoMap; half4 _Color1;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			c.rgb *= tex2D(_DetailAlbedoMap, IN.uv_MainTex * 4).rgb * _Color1.rgb * 2;
			half4 m = tex2D(_Metallic, IN.uv_MainTex);
			o.Albedo = c.rgb;
			o.Alpha = c.a;
			o.Metallic = saturate(m.r * _MainMetallicPower);
			o.Smoothness = saturate(m.a * _MainSmoothnessPower);
			o.Occlusion = lerp(1, m.g, saturate(_OcclusionStrength));
			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
