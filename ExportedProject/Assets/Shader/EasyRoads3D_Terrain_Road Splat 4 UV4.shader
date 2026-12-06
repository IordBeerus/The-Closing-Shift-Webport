Shader "EasyRoads3D/Terrain/Road Splat 4 UV4" {
	Properties {
		[Header(Terrain Splatmap)] _Control ("Control (RGB)", 2D) = "red" {}
		_Splat0 ("Terrain Splat 1 (R)", 2D) = "white" {}
		_Normal0 ("Normal 1 (R)", 2D) = "bump" {}
		_Splat1 ("Terrain Splat 2 (G)", 2D) = "white" {}
		_Normal1 ("Normal 2 (G)", 2D) = "bump" {}
		_Splat2 ("Terrain Splat 3 (B)", 2D) = "white" {}
		_Normal2 ("Normal 3 (B)", 2D) = "bump" {}
		_Splat3 ("Terrain Splat 4 (A)", 2D) = "white" {}
		_Normal3 ("Normal 4 (A)", 2D) = "bump" {}
		_Metallic0 ("Metallic 1", Range(0, 1)) = 0
		_Smoothness0 ("Smoothness 1", Range(0, 1)) = 0
		_Metallic1 ("Metallic 2", Range(0, 1)) = 0
		_Smoothness1 ("Smoothness 2", Range(0, 1)) = 0
		_Metallic2 ("Metallic 3", Range(0, 1)) = 0
		_Smoothness2 ("Smoothness 3", Range(0, 1)) = 0
		_Metallic3 ("Metallic 4", Range(0, 1)) = 0
		_Smoothness3 ("Smoothness 4", Range(0, 1)) = 1
		[Header(Road Texture)] _MainTex ("Diffuse", 2D) = "white" {}
		_MainTexNormal ("Normal", 2D) = "bump" {}
		_BaseMap ("BaseMap (RGB)", 2D) = "white" {}
		_Color ("Main Color", Vector) = (1,1,1,1)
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
		half _Metallic0, _Metallic1, _Metallic2, _Metallic3, _Smoothness0, _Smoothness1, _Smoothness2, _Smoothness3;
		struct Input { float2 uv_Control; float2 uv_Splat0; float2 uv_Splat1; float2 uv_Splat2; float2 uv_Splat3; float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 s = tex2D(_Control, IN.uv_Control);
			s /= max(dot(s, 1), 1e-3);
			half4 c = tex2D(_Splat0, IN.uv_Splat0) * s.r + tex2D(_Splat1, IN.uv_Splat1) * s.g + tex2D(_Splat2, IN.uv_Splat2) * s.b + tex2D(_Splat3, IN.uv_Splat3) * s.a;
			float3 n = UnpackNormal(tex2D(_Normal0, IN.uv_Splat0)) * s.r + UnpackNormal(tex2D(_Normal1, IN.uv_Splat1)) * s.g + UnpackNormal(tex2D(_Normal2, IN.uv_Splat2)) * s.b + UnpackNormal(tex2D(_Normal3, IN.uv_Splat3)) * s.a;
			half4 r = tex2D(_MainTex, IN.uv_MainTex);
			c.rgb = lerp(c.rgb, r.rgb, r.a);
			o.Albedo = c.rgb * _Color.rgb; o.Alpha = 1;
			o.Normal = normalize(n);
			o.Metallic = dot(s, half4(_Metallic0, _Metallic1, _Metallic2, _Metallic3));
			o.Smoothness = dot(s, half4(_Smoothness0, _Smoothness1, _Smoothness2, _Smoothness3));
		}
		ENDCG
	}
	Fallback "Diffuse"
}
