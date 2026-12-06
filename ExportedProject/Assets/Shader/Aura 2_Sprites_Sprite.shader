Shader "Aura 2/Sprites/Sprite" {
	Properties {
		_MainTex ("Sprite", 2D) = "white" {}
		[Toggle(_TWOSIDEDILLUMINATION_ON)] _TWOSIDEDILLUMINATION ("TWO SIDED ILLUMINATION", Float) = 1
		[Toggle(_FLIPFACE_ON)] _FLIPFACE ("FLIP FACE", Float) = 0
		_Cutoff ("Mask Clip Value", Float) = 0.5
		[HideInInspector] _texcoord ("", 2D) = "white" {}
		[HideInInspector] __dirty ("", Float) = 1
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="AlphaTest" "RenderType"="TransparentCutout" }
		LOD 300
		Cull Off
		CGPROGRAM
		#pragma surface surf Lambert addshadow
		#pragma target 3.0

		sampler2D _MainTex; half _Cutoff;
		struct Input { float2 uv_MainTex; float4 color : COLOR; };

		void surf (Input IN, inout SurfaceOutput o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * IN.color;
			clip(c.a - _Cutoff);
			o.Albedo = c.rgb; o.Alpha = 1;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
