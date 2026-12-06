Shader "Hidden/Nature/Snowy Tree Creator Leaves Optimized" {
	Properties {
		_Color ("Main Color", Vector) = (1,1,1,1)
		_TranslucencyColor ("Translucency Color", Vector) = (0.73,0.85,0.41,1)
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.3
		_TranslucencyViewDependency ("View dependency", Range(0, 1)) = 0.7
		_ShadowStrength ("Shadow Strength", Range(0, 1)) = 0.8
		_ShadowOffsetScale ("Shadow Offset Scale", Float) = 1
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_ShadowTex ("Shadow (RGB)", 2D) = "white" {}
		_BumpSpecMap ("Normalmap (GA) Spec (R) Shadow Offset (B)", 2D) = "bump" {}
		_TranslucencyMap ("Trans (B) Gloss(A)", 2D) = "white" {}
		[HideInInspector] _TreeInstanceColor ("TreeInstanceColor", Vector) = (1,1,1,1)
		[HideInInspector] _TreeInstanceScale ("TreeInstanceScale", Vector) = (1,1,1,1)
		[HideInInspector] _SquashAmount ("Squash", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		LOD 300
		Cull Off
		CGPROGRAM
		#pragma surface surf Lambert addshadow
		#pragma target 3.0

		sampler2D _MainTex;
		half _Cutoff;
		half4 _Color;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutput o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex);
			clip(c.a - _Cutoff);
			o.Albedo = c.rgb * _Color.rgb; o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
