Shader "NatureManufacture Shaders/Trees/Tree_Leaves_Specular" {
	Properties {
		_Cutoff ("Mask Clip Value", Float) = 0.5
		_MainTex ("MainTex", 2D) = "white" {}
		_HealthyColor ("Healthy Color", Vector) = (1,0.9735294,0.9338235,1)
		_DryColor ("Dry Color", Vector) = (0.8676471,0.818369,0.6124567,1)
		_ColorNoiseSpread ("Color Noise Spread", Float) = 50
		[NoScaleOffset] _BumpMap ("BumpMap", 2D) = "white" {}
		_SpecularPower ("Specular Power", Range(0, 2)) = 0
		[NoScaleOffset] _AmbientOcclusionGSmoothnessA ("Ambient Occlusion (G) Smoothness (A)", 2D) = "white" {}
		_AmbientOcclusionPower ("Ambient Occlusion Power", Range(0, 1)) = 1
		_SmoothnessPower ("Smoothness Power", Range(0, 2)) = 0
		_InitialBend ("Wind Initial Bend", Float) = 1
		_Stiffness ("Wind Stiffness", Float) = 1
		_Drag ("Wind Drag", Float) = 1
		_ShiverDrag ("Wind Shiver Drag", Float) = 0.05
		_WindNormalInfluence ("Wind Normal Influence", Float) = 0
		_ShiverDirectionality ("Wind Shiver Directionality", Range(0, 1)) = 0.5
		[Toggle] _BackFaceMirrorNormal ("BackFace Mirror Normal", Float) = 0
		[Toggle(_TOUCHREACTACTIVE_ON)] _TouchReactActive ("TouchReactActive", Float) = 0
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		LOD 300
		Cull Off
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _AmbientOcclusionGSmoothnessA;
		half4 _HealthyColor; half _Cutoff, _AmbientOcclusionPower, _SmoothnessPower;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex);
			clip(c.a - _Cutoff);
			half4 m = tex2D(_AmbientOcclusionGSmoothnessA, IN.uv_MainTex);
			o.Albedo = c.rgb * _HealthyColor.rgb; o.Alpha = 1;
			o.Normal = UnpackNormal(tex2D(_BumpMap, IN.uv_MainTex));
			o.Occlusion = lerp(1, m.g, _AmbientOcclusionPower);
			o.Smoothness = saturate(m.a * _SmoothnessPower);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
