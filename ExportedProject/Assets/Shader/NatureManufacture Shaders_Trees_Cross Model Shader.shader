Shader "NatureManufacture Shaders/Trees/Cross Model Shader" {
	Properties {
		_Cutoff ("Mask Clip Value", Float) = 0.65
		_ColorAdjustment ("Color Adjustment", Vector) = (1,1,1,0)
		_MainTex ("MainTex", 2D) = "white" {}
		_HealthyColor ("Healthy Color", Vector) = (1,0.9735294,0.9338235,1)
		_Smooothness ("Smooothness", Float) = 0.3
		_AO ("AO", Float) = 1
		[NoScaleOffset] _BumpMap ("BumpMap", 2D) = "bump" {}
		_BumpScale ("BumpScale", Range(0, 3)) = 1
		_InitialBend ("Wind Initial Bend", Float) = 1
		_Stiffness ("Wind Stiffness", Float) = 1
		_Drag ("Wind Drag", Float) = 0.2
		_NewNormal ("Vertex Normal Multiply", Vector) = (0,0,0,0)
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

		sampler2D _MainTex, _BumpMap;
		half4 _HealthyColor; half _Cutoff, _Smooothness, _AO, _BumpScale;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex);
			clip(c.a - _Cutoff);
			o.Albedo = c.rgb * _HealthyColor.rgb; o.Alpha = 1;
			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
			o.Smoothness = _Smooothness;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
