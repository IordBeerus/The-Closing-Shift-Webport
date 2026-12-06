Shader "NatureManufacture Shaders/Standard Metalic Cross Road Material Parallax" {
	Properties {
		_Cutoff ("Mask Clip Value", Float) = 0.5
		_TextureSample1 ("Second Road Noise Mask", 2D) = "white" {}
		_SecondRoadNoiseMaskPower ("Second Road Noise Mask Power", Range(0, 10)) = 0.1
		_SecondRoadNoiseMaskTreshold ("Second Road Noise Mask Treshold", Range(0, 10)) = 1
		_MainRoadColor ("Main Road Color", Vector) = (1,1,1,1)
		_MainRoadBrightness ("Main Road Brightness", Float) = 1
		_MainTex ("Main Road Albedo_T", 2D) = "white" {}
		[Toggle] _MainRoadUV3 ("Main Road UV3", Float) = 0
		_MainRoadAlphaCutOut ("Main Road Alpha CutOut", Range(0, 2)) = 1
		_BumpMap ("Main Road Normal", 2D) = "bump" {}
		_BumpScale ("Main Road BumpScale", Range(0, 5)) = 0
		_MetalicRAmbientOcclusionGHeightBEmissionA ("Main Road Metallic (R) Ambient Occlusion (G) Height (B) Smoothness (A)", 2D) = "white" {}
		_MainRoadMetalicPower ("Main Road Metalic Power", Range(0, 2)) = 0
		_MainRoadAmbientOcclusionPower ("Main Road Ambient Occlusion Power", Range(0, 1)) = 1
		_MainRoadParallaxPower ("Main Road Parallax Power", Range(0, 0.1)) = 0
		_MainRoadSmoothnessPower ("Main Road Smoothness Power", Range(0, 2)) = 1
		_SecondRoadColor ("Second Road Color", Vector) = (1,1,1,1)
		_SecondRoadBrightness ("Second Road Brightness", Float) = 1
		_TextureSample3 ("Second Road Albedo_T", 2D) = "white" {}
		[Toggle] _SecondRoadUV3 ("Second Road UV3", Float) = 0
		[Toggle(_IGNORESECONDROADALPHA_ON)] _IgnoreSecondRoadAlpha ("Ignore Second Road Alpha", Float) = 0
		_SecondRoadAlphaCutOut ("Second Road Alpha CutOut", Range(0, 2)) = 1
		_SecondRoadNormal ("Second Road Normal", 2D) = "bump" {}
		_SecondRoadNormalScale ("Second Road Normal Scale", Range(0, 5)) = 0
		_SecondRoadNormalBlend ("Second Road Normal Blend", Range(0, 1)) = 0.8
		_SecondRoadMetallicRAmbientocclusionGHeightBSmoothnessA ("Second Road Metallic (R) Ambient occlusion (G) Height (B) Smoothness (A)", 2D) = "white" {}
		_SecondRoadMetalicPower ("Second Road Metalic Power", Range(0, 2)) = 1
		_SecondRoadAmbientOcclusionPower ("Second Road Ambient Occlusion Power", Range(0, 1)) = 1
		_SecondRoadParallaxPower ("Second Road Parallax Power", Range(-0.1, 0.1)) = 0
		_SecondRoadSmoothnessPower ("Second Road Smoothness Power", Range(0, 2)) = 1
		_CrossRoadColor ("Cross Road Color", Vector) = (1,1,1,1)
		_CrossRoadBrightness ("Cross Road Brightness", Float) = 1
		_TextureSample4 ("Cross Road Albedo_T", 2D) = "white" {}
		[Toggle] _CrossRoadUV3 ("Cross Road UV3", Float) = 0
		[Toggle(_IGNORECROSSROADALPHA_ON)] _IgnoreCrossRoadAlpha ("Ignore Cross Road Alpha", Float) = 0
		_CrossRoadAlphaCutOut ("Cross Road Alpha CutOut", Range(0, 2)) = 1
		_CrossRoadNormal ("Cross Road Normal", 2D) = "bump" {}
		_CrossRoadNormalScale ("Cross Road Normal Scale", Range(0, 5)) = 0
		_CrossRoadMetallicRAmbientocclusionGHeightBSmoothnessA ("Cross Road Metallic (R) Ambient occlusion (G) Height (B) Smoothness (A)", 2D) = "white" {}
		_CrossRoadMetallicPower ("Cross Road Metallic Power", Range(0, 2)) = 1
		_CrossRoadAmbientOcclusionPower ("Cross Road Ambient Occlusion Power", Range(0, 1)) = 1
		_CrossRoadParallaxPower ("Cross Road Parallax Power", Range(-0.1, 0.1)) = 0
		_CrossRoadSmoothnessPower ("Cross Road Smoothness Power", Range(0, 2)) = 1
		_DetailAlbedoMap ("DetailAlbedoMap", 2D) = "black" {}
		_DetailAlbedoPower ("Main Road Detail Albedo Power", Range(0, 2)) = 0
		_Float3 ("Cross Road Detail Albedo Power", Range(0, 2)) = 2
		_Float2 ("Second Road Detail Albedo Power", Range(0, 2)) = 0
		_DetailNormalMap ("DetailNormalMap", 2D) = "bump" {}
		_DetailNormalMapScale ("Main Road DetailNormalMapScale", Range(0, 5)) = 0
		_Float0 ("Cross Road Detail NormalMap Scale", Range(0, 5)) = 0
		_Float1 ("Second Road DetailNormalMapScale", Range(0, 5)) = 0
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] _texcoord3 ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
		[Header(Forward Rendering Options)] [ToggleOff] _SpecularHighlights ("Specular Highlights", Float) = 1
		[ToggleOff] _GlossyReflections ("Reflections", Float) = 1
		[Header(Terrain Z Fighting Offset)] _OffsetFactor ("Offset Factor", Range(0, -10)) = -2
		_OffsetUnit ("Offset Unit", Range(0, -10)) = 0
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		LOD 300
		Offset [_OffsetFactor], [_OffsetUnit]
		CGPROGRAM
		#pragma surface surf Standard fullforwardshadows addshadow
		#pragma target 3.0

		sampler2D _MainTex, _BumpMap, _MetalicRAmbientOcclusionGHeightBEmissionA;
		half4 _MainRoadColor;
		half _MainRoadBrightness, _MainRoadAlphaCutOut, _BumpScale, _MainRoadMetalicPower, _MainRoadAmbientOcclusionPower, _MainRoadSmoothnessPower, _Cutoff;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex);
			clip(c.a * _MainRoadAlphaCutOut - _Cutoff);
			half4 m = tex2D(_MetalicRAmbientOcclusionGHeightBEmissionA, IN.uv_MainTex);
			o.Albedo = c.rgb * _MainRoadColor.rgb * _MainRoadBrightness; o.Alpha = 1;
			o.Normal = UnpackScaleNormal(tex2D(_BumpMap, IN.uv_MainTex), _BumpScale);
			o.Metallic = saturate(m.r * _MainRoadMetalicPower);
			o.Occlusion = lerp(1, m.g, _MainRoadAmbientOcclusionPower);
			o.Smoothness = saturate(m.a * _MainRoadSmoothnessPower);
		}
		ENDCG
	}
	Fallback "Diffuse"
}
