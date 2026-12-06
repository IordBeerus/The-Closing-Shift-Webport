Shader "RCCSkidmarks" {
	Properties {
		_Color ("Main Color", Vector) = (1,1,1,1)
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" "ForceNoShadowCasting"="True" }
		LOD 300
		Offset -1, -1
		CGPROGRAM
		#pragma surface surf Lambert alpha:fade
		#pragma target 3.0

		sampler2D _MainTex; half4 _Color;
		struct Input { float2 uv_MainTex; float4 color : COLOR; };

		void surf (Input IN, inout SurfaceOutput o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb; o.Alpha = c.a * IN.color.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
