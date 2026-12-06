Shader "EasyRoads3D/ER Dirt Road Fade In - Out" {
	Properties {
		[Space] [Header(Road)] [Space] _MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_Metallic ("Metallic (R) AO (G) Smoothness (A)", 2D) = "gray" {}
		_MainMetallicPower1 ("Metallic Power", Range(0, 2)) = 0
		_MainSmoothnessPower1 ("Smoothness Power", Range(0, 2)) = 1
		_OcclusionStrength1 ("Ambient Occlusion Power", Range(0, 2)) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_BumpScale ("Normal Map Scale", Range(0, 4)) = 1
		[Space] [Space] [Header(Terrain Z Fighting Offset)] [Space] _OffsetFactor ("Offset Factor", Range(0, -10)) = -1
		_OffsetUnit ("Offset Unit", Range(0, -10)) = -1
		[Space] [HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="AlphaTest+50" "RenderType"="Transparent" "IgnoreProjector"="True" "ForceNoShadowCasting"="True" }
		LOD 300
		Offset [_OffsetFactor], [_OffsetUnit]
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows decal:blend
		#pragma target 3.0

		sampler2D _MainTex, _Metallic, _BumpMap;
		half4 _Color;
		half _MainMetallicPower1, _MainSmoothnessPower1, _OcclusionStrength1, _BumpScale;
		struct Input { float2 uv_MainTex; float4 color : COLOR; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			c.a *= IN.color.a;
			half4 m = tex2D(_Metallic, IN.uv_MainTex);
			o.Albedo = c.rgb;
			o.Alpha = c.a;
			o.Metallic = saturate(m.r * _MainMetallicPower1);
			o.Smoothness = saturate(m.a * _MainSmoothnessPower1);
			o.Occlusion = lerp(1, m.g, saturate(_OcclusionStrength1));
			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
