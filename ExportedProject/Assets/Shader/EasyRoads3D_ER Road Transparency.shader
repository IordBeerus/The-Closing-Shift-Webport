Shader "EasyRoads3D/ER Road Transparency" {
	Properties {
		[Header(Road Texture)] _MainTex ("Road", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_BumpMap ("Road Normal", 2D) = "bump" {}
		_Metallic ("Road Metallic/Smoothness", 2D) = "black" {}
		[Header(Terrain Z Fighting Offset)] _OffsetFactor ("Offset Factor", Range(0, -10)) = -2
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

		sampler2D _MainTex, _BumpMap, _Metallic;
		half4 _Color;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			half4 m = tex2D(_Metallic, IN.uv_MainTex);
			o.Albedo = c.rgb; o.Alpha = c.a;
			o.Metallic = m.r; o.Smoothness = m.a;
			o.Normal = UnpackNormal(tex2D(_BumpMap, IN.uv_MainTex));
		}
		ENDCG
	}
	Fallback "Diffuse"
}
