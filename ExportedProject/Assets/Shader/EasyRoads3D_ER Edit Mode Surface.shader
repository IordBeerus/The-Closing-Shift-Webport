Shader "EasyRoads3D/ER Edit Mode Surface" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		[Space] [Space] [Header(Active State)] [Space] [Toggle] _Show ("Show Surfaces", Range(0, 1)) = 1
		[Space] [Space] [Header(Terrain Z Fighting Offset)] [Space] _OffsetFactor ("Offset Factor", Range(0, -10)) = -1
		_OffsetUnit ("Offset Unit", Range(0, -10)) = -1
		[Space] [HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		LOD 300
		Offset [_OffsetFactor], [_OffsetUnit]
		CGPROGRAM
		#pragma surface surf Lambert alpha:fade
		#pragma target 3.0

		half4 _Color; half _Show;
		struct Input { float3 worldPos; };

		void surf (Input IN, inout SurfaceOutput o) {
			o.Albedo = _Color.rgb; o.Alpha = _Color.a * _Show;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
