Shader "EasyRoads3D/Terrain/ER Terrain Mesh Tesselation" {
	Properties {
		[Header(Terrain Splatmap)] [Space(10)] _terrainSize ("Terrain Size", Float) = 500
		_Control ("Control (RGB)", 2D) = "red" {}
		[Space(25)] _Splat0 ("Terrain Splat 1 (R)", 2D) = "white" {}
		_Normal0 ("Normal 1 (R)", 2D) = "bump" {}
		_splatTyle0 ("Tiling", Float) = 1
		[Space(25)] _Splat1 ("Terrain Splat 2 (G)", 2D) = "white" {}
		_Normal1 ("Normal 2 (G)", 2D) = "bump" {}
		_splatTyle1 ("Tiling", Float) = 1
		[Space(25)] _Splat2 ("Terrain Splat 3 (B)", 2D) = "white" {}
		_Normal2 ("Normal 3 (B)", 2D) = "bump" {}
		_splatTyle2 ("Tiling", Float) = 1
		[Space(25)] _Splat3 ("Terrain Splat 4 (A)", 2D) = "white" {}
		_Normal3 ("Normal 4 (A)", 2D) = "bump" {}
		_splatTyle3 ("Tiling", Float) = 1
		[Space(25)] _Metallic0 ("Metallic 0", Range(0, 1)) = 0
		_Metallic1 ("Metallic 1", Range(0, 1)) = 0
		_Metallic2 ("Metallic 2", Range(0, 1)) = 0
		_Metallic3 ("Metallic 3", Range(0, 1)) = 0
		_Smoothness0 ("Smoothness 0", Range(0, 1)) = 0
		_Smoothness1 ("Smoothness 1", Range(0, 1)) = 0
		_Smoothness2 ("Smoothness 2", Range(0, 1)) = 0
		_Smoothness3 ("Smoothness 3", Range(0, 1)) = 1
		[Space(25)] [Header(Surface Textures)] [Space(10)] _MainTex ("Red Color Texture", 2D) = "white" {}
		_NormalMap ("Normalmap", 2D) = "bump" {}
		_greenTex ("Green Color Texture", 2D) = "white" {}
		_greenNormalMap ("Normalmap", 2D) = "bump" {}
		[Space(25)] [Header(Tesselation)] [Space(10)] _Tess ("Level", Range(1, 32)) = 4
		_DispTex ("Disp Texture", 2D) = "gray" {}
		_Displacement ("Displacement", Range(0, 5)) = 0.3
		[Space(25)] [Header(Additional Settings)] [Space(10)] _Color ("Color", Vector) = (1,1,1,0)
		_SpecColor ("Spec color", Vector) = (0.5,0.5,0.5,0.5)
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
		half _terrainSize, _splatTyle0, _splatTyle1, _splatTyle2, _splatTyle3;
		struct Input { float2 uv_Control; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 s = tex2D(_Control, IN.uv_Control);
			s /= max(dot(s, 1), 1e-3);
			half4 c = tex2D(_Splat0, IN.uv_Control * (_terrainSize / max(_splatTyle0, 0.01))) * s.r + tex2D(_Splat1, IN.uv_Control * (_terrainSize / max(_splatTyle1, 0.01))) * s.g + tex2D(_Splat2, IN.uv_Control * (_terrainSize / max(_splatTyle2, 0.01))) * s.b + tex2D(_Splat3, IN.uv_Control * (_terrainSize / max(_splatTyle3, 0.01))) * s.a;
			float3 n = UnpackNormal(tex2D(_Normal0, IN.uv_Control * (_terrainSize / max(_splatTyle0, 0.01)))) * s.r + UnpackNormal(tex2D(_Normal1, IN.uv_Control * (_terrainSize / max(_splatTyle1, 0.01)))) * s.g + UnpackNormal(tex2D(_Normal2, IN.uv_Control * (_terrainSize / max(_splatTyle2, 0.01)))) * s.b + UnpackNormal(tex2D(_Normal3, IN.uv_Control * (_terrainSize / max(_splatTyle3, 0.01)))) * s.a;
			o.Albedo = c.rgb * _Color.rgb; o.Alpha = 1;
			o.Normal = normalize(n);
			o.Metallic = dot(s, half4(_Metallic0, _Metallic1, _Metallic2, _Metallic3));
			o.Smoothness = dot(s, half4(_Smoothness0, _Smoothness1, _Smoothness2, _Smoothness3));
		}
		ENDCG
	}
	Fallback "Diffuse"
}
