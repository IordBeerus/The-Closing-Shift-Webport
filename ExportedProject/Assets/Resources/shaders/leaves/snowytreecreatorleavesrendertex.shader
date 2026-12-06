Shader "Hidden/Nature/Snowy Tree Creator Leaves Rendertex" {
	Properties {
		_TranslucencyColor ("Translucency Color", Vector) = (0.73,0.85,0.41,1)
		_Cutoff ("Alpha cutoff", Range(0, 1)) = 0.5
		_HalfOverCutoff ("0.5 / alpha cutoff", Range(0, 1)) = 1
		_TranslucencyViewDependency ("View dependency", Range(0, 1)) = 0.7
		_MainTex ("Base (RGB) Alpha (A)", 2D) = "white" {}
		_BumpSpecMap ("Normalmap (GA) Spec (R) Shadow Offset (B)", 2D) = "bump" {}
		_TranslucencyMap ("Trans (B) Gloss(A)", 2D) = "white" {}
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
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutput o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex);
			clip(c.a - _Cutoff);
			o.Albedo = c.rgb; o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
