Shader "NatureManufacture Shaders/Trees/Tree Bark Metalic" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,0)
		_MainTex ("MainTex", 2D) = "white" {}
		[NoScaleOffset] _BumpMap ("BumpMap", 2D) = "bump" {}
		_BumpScale ("BumpScale", Range(0, 5)) = 1
		[NoScaleOffset] _MetalicRAOGSmothnessA ("Metalic (R) AO (G) Smothness (A)", 2D) = "white" {}
		_MetallicPower ("Metallic Power", Range(0, 2)) = 0
		_AmbientOcclusionPower ("Ambient Occlusion Power", Range(0, 1)) = 1
		_SmoothnessPower ("Smoothness Power", Range(0, 2)) = 0
		_DetailMask ("DetailMask", 2D) = "black" {}
		_DetailAlbedoMap ("DetailAlbedoMap", 2D) = "white" {}
		[Toggle(_DETALUSEUV3_ON)] _DetalUseUV3 ("Detal Use UV3", Float) = 0
		[NoScaleOffset] _DetailNormalMap ("DetailNormalMap", 2D) = "bump" {}
		_DetailNormalMapScale ("DetailNormalMapScale", Range(0, 5)) = 1
		[NoScaleOffset] _DetailMetalicRAOGSmothnessA ("Detail Metalic (R) AO (G) Smothness (A) ", 2D) = "white" {}
		_InitialBend ("Wind Initial Bend", Float) = 1
		_Stiffness ("Wind Stiffness", Float) = 1
		_Drag ("Wind Drag", Float) = 1
		[Toggle(_TOUCHREACTACTIVE_ON)] _TouchReactActive ("TouchReactActive", Float) = 0
		[HideInInspector] _texcoord3 ("", 2D) = "white" {}
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _MetalicRAOGSmothnessA;
		half4 _Color; half _BumpScale, _MetallicPower, _AmbientOcclusionPower, _SmoothnessPower;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			half4 m = tex2D(_MetalicRAOGSmothnessA, IN.uv_MainTex);
			o.Albedo = c.rgb; o.Alpha = 1;
			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
			o.Metallic = saturate(m.r * _MetallicPower);
			o.Occlusion = lerp(1, m.g, _AmbientOcclusionPower);
			o.Smoothness = saturate(m.a * _SmoothnessPower);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
