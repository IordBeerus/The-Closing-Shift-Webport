Shader "Nature/Snowy Tree Creator Leaves" {
	Properties {
		_Color ("Main Color", Vector) = (1,1,1,1)
		_Shininess ("Shininess", Range(0.01, 1)) = 0.078125
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_BumpMap ("Normalmap", 2D) = "bump" {}
		_GlossMap ("Gloss (A)", 2D) = "black" {}
		_TranslucencyMap ("Translucency (A)", 2D) = "white" {}
		_ShadowOffset ("Shadow Offset (A)", 2D) = "black" {}
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.3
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
