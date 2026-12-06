Shader "EasyRoads3D/ER Dual Road Blend" {
	Properties {
		[Header(Road 1)] _MainTex ("Albedo", 2D) = "white" {}
		_Color ("Color", Vector) = (1,1,1,1)
		_BumpMap ("Normal", 2D) = "bump" {}
		_Metallic ("Metallic", Range(0, 1)) = 0
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		[Space] [Header(Road 2)] _SecondTex ("Albedo", 2D) = "white" {}
		_Color2 ("Color", Vector) = (1,1,1,1)
		_BumpMap2 ("Normal", 2D) = "bump" {}
		_Metallic2 ("Metallic", Range(0, 1)) = 0
		_Glossiness2 ("Smoothness", Range(0, 1)) = 0.5
		[Space] _maskTex ("Blend Mask", 2D) = "white" {}
		_Cutoff ("Alpha Cutoff", Range(0, 1)) = 0.5
		_Threshold ("Blend Threshold", Range(0.001, 1)) = 1
		[Header(Terrain Z Fighting Offset)] _OffsetFactor ("Offset Factor", Range(0, -10)) = -1
		_OffsetUnit ("Offset Unit", Range(0, -10)) = -1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300
		Offset [_OffsetFactor], [_OffsetUnit]
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _SecondTex, _BumpMap2, _maskTex;
		half4 _Color, _Color2;
		half _Metallic, _Glossiness, _Metallic2, _Glossiness2, _Threshold, _Cutoff;
		struct Input { float2 uv_MainTex; float2 uv_SecondTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 a = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			half4 b = tex2D(_SecondTex, IN.uv_SecondTex) * _Color2;
			half k = saturate(tex2D(_maskTex, IN.uv_MainTex).r / max(_Threshold, 0.001));
			half4 c = lerp(a, b, k);
			o.Albedo = c.rgb; o.Alpha = a.a;
			o.Metallic = lerp(_Metallic, _Metallic2, k);
			o.Smoothness = lerp(_Glossiness, _Glossiness2, k);
			o.Normal = normalize(lerp(UnpackNormal(tex2D(_BumpMap, IN.uv_MainTex)), UnpackNormal(tex2D(_BumpMap2, IN.uv_SecondTex)), k));
		}
		ENDCG
	}
	Fallback "Diffuse"
}
