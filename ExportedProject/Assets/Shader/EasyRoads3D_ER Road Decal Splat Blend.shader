Shader "EasyRoads3D/ER Road Decal Splat Blend" {
	Properties {
		_Control ("Control (RGB)", 2D) = "red" {}
		_Detail1 ("Detail", 2D) = "white" {}
		_Normal1 ("Detail Normal", 2D) = "bump" {}
		_Metallic1 ("Metallic 1", Range(0, 1)) = 0
		_Smoothness1 ("Smoothness 1", Range(0, 1)) = 0
		_MainTex ("Road", 2D) = "white" {}
		_NormalRoad ("Road Normal", 2D) = "bump" {}
		_MetallicRoad ("Road Metallic", Range(0, 1)) = 0
		_SmoothnessRoad ("Road Smoothness", Range(0, 1)) = 0
		_Color ("Main Color", Vector) = (1,1,1,1)
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		[Header(Terrain Z Fighting Offset)] _OffsetFactor ("Offset Factor", Range(0, -10)) = -1
		_OffsetUnit ("Offset Unit", Range(0, -10)) = -1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="AlphaTest+50" "RenderType"="Transparent" "IgnoreProjector"="True" "ForceNoShadowCasting"="True" }
		LOD 300
		Offset [_OffsetFactor], [_OffsetUnit]
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows decal:blend
		#pragma target 3.0

		sampler2D _MainTex, _NormalRoad;
		half4 _Color; half _MetallicRoad, _SmoothnessRoad, _Cutoff;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb; o.Alpha = c.a;
			o.Metallic = _MetallicRoad; o.Smoothness = _SmoothnessRoad;
			o.Normal = UnpackNormal(tex2D(_NormalRoad, IN.uv_MainTex));
		}
		ENDCG
	}
	Fallback "Diffuse"
}
