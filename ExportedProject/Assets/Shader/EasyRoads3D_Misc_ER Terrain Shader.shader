Shader "EasyRoads3D/Misc/ER Terrain Shader" {
	Properties {
		[HideInInspector] _Control ("Control (RGBA)", 2D) = "red" {}
		[HideInInspector] _Splat3 ("Layer 3 (A)", 2D) = "white" {}
		[HideInInspector] _Splat2 ("Layer 2 (B)", 2D) = "white" {}
		[HideInInspector] _Splat1 ("Layer 1 (G)", 2D) = "white" {}
		[HideInInspector] _Splat0 ("Layer 0 (R)", 2D) = "white" {}
		[HideInInspector] _Normal3 ("Normal 3 (A)", 2D) = "bump" {}
		[HideInInspector] _Normal2 ("Normal 2 (B)", 2D) = "bump" {}
		[HideInInspector] _Normal1 ("Normal 1 (G)", 2D) = "bump" {}
		[HideInInspector] _Normal0 ("Normal 0 (R)", 2D) = "bump" {}
		[HideInInspector] _MainTex ("BaseMap (RGB)", 2D) = "white" {}
		[HideInInspector] _Color ("Main Color", Vector) = (1,1,1,1)
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _Control, _Splat0, _Splat1, _Splat2, _Splat3, _Normal0, _Normal1, _Normal2, _Normal3, _MainTex;
		half4 _Color;
		struct Input { float2 uv_Control; float2 uv_Splat0; float2 uv_Splat1; float2 uv_Splat2; float2 uv_Splat3; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 s = tex2D(_Control, IN.uv_Control);
			s /= max(dot(s, 1), 1e-3);
			half4 c = tex2D(_Splat0, IN.uv_Splat0) * s.r + tex2D(_Splat1, IN.uv_Splat1) * s.g + tex2D(_Splat2, IN.uv_Splat2) * s.b + tex2D(_Splat3, IN.uv_Splat3) * s.a;
			float3 n = UnpackNormal(tex2D(_Normal0, IN.uv_Splat0)) * s.r + UnpackNormal(tex2D(_Normal1, IN.uv_Splat1)) * s.g + UnpackNormal(tex2D(_Normal2, IN.uv_Splat2)) * s.b + UnpackNormal(tex2D(_Normal3, IN.uv_Splat3)) * s.a;
			o.Albedo = c.rgb * _Color.rgb; o.Alpha = 1;
			o.Normal = normalize(n);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
