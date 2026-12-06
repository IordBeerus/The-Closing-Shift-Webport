Shader "UVFree/StandardMetallic/Single-Texture" {
	Properties {
		[HideInInspector] _TriplanarSpace ("Triplanar Space", Float) = 0
		_TexPower ("Texture Power", Range(0, 20)) = 10
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_VertexColorStrength ("Vertex Color Strength", Range(0, 1)) = 1
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		[Gamma] _Metallic ("Metallic", Range(0, 1)) = 0
		_MetallicGlossMap ("Metallic", 2D) = "black" {}
		_UsingMetallicGlossMap ("Using Metallic Gloss Map", Float) = 0
		[ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _GlossyReflections ("Glossy Reflections", Float) = 1
		_BumpScale ("Bump Scale", Float) = 1
		_BumpMap ("Normal Map", 2D) = "bump" {}
		_Parallax ("Height Scale", Range(0.005, 0.08)) = 0.02
		_ParallaxMap ("Height Map", 2D) = "black" {}
		_OcclusionStrength ("Occlusion Strength", Range(0, 1)) = 1
		_OcclusionMap ("Occlusion", 2D) = "white" {}
		_EmissionColor ("Emission Color", Vector) = (0,0,0,1)
		_EmissionMap ("Emission", 2D) = "white" {}
		_DetailMask ("Detail Mask", 2D) = "white" {}
		_DetailAlbedoMap ("Detail Albedo x2", 2D) = "grey" {}
		_DetailNormalMapScale ("Scale", Float) = 1
		_DetailNormalMap ("Normal Map", 2D) = "bump" {}
		[HideInInspector] _EmissionScaleUI ("Scale", Float) = 0
		[HideInInspector] _EmissionColorUI ("Color", Vector) = (1,1,1,1)
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "RenderType"="Opaque" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows vertex:vert
		#pragma target 3.0

		sampler2D _MainTex, _MetallicGlossMap, _BumpMap, _OcclusionMap, _EmissionMap;
		float4 _MainTex_ST;
		half4 _Color, _EmissionColor;
		half _TriplanarSpace, _TexPower, _VertexColorStrength, _Glossiness, _Metallic, _UsingMetallicGlossMap, _OcclusionStrength;
		half4 Tri (sampler2D t, float3 p, float3 w) {
			return tex2D(t, p.zy * _MainTex_ST.xy) * w.x + tex2D(t, p.xz * _MainTex_ST.xy) * w.y + tex2D(t, p.xy * _MainTex_ST.xy) * w.z;
		}
		struct Input { float3 worldPos; float3 worldNormal; float3 objPos; float3 objNormal; float4 color : COLOR; };
		void vert (inout appdata_full v, out Input o) {
			UNITY_INITIALIZE_OUTPUT(Input, o);
			o.objPos = v.vertex.xyz;
			o.objNormal = v.normal;
		}
		void surf (Input IN, inout SurfaceOutputStandard o) {
			float3 p = _TriplanarSpace > 0.5 ? IN.objPos : IN.worldPos;
			float3 n = _TriplanarSpace > 0.5 ? IN.objNormal : IN.worldNormal;
			float3 w = pow(abs(n), max(_TexPower, 1));
			w /= max(w.x + w.y + w.z, 1e-4);
			half4 c = Tri(_MainTex, p, w) * _Color;
			c.rgb *= lerp(1, IN.color.rgb, _VertexColorStrength);
			o.Albedo = c.rgb;
			half4 mg = Tri(_MetallicGlossMap, p, w);
			o.Metallic = _UsingMetallicGlossMap > 0.5 ? mg.r : _Metallic;
			o.Smoothness = _UsingMetallicGlossMap > 0.5 ? mg.a : _Glossiness;
			o.Occlusion = lerp(1, Tri(_OcclusionMap, p, w).g, _OcclusionStrength);
			o.Emission = Tri(_EmissionMap, p, w).rgb * _EmissionColor.rgb;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
