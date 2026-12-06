Shader "Custom/UVLightReveal" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
		_MainTex ("Albedo (RGB)", 2D) = "white" {}
		_Glossiness ("Smoothness", Range(0, 1)) = 0.5
		_Metallic ("Metallic", Range(0, 1)) = 0
		_LightDirection ("Light Direction", Vector) = (0,0,1,0)
		_LightPosition ("Light Position", Vector) = (0,0,0,0)
		_LightAngle ("Light Angle", Range(0, 180)) = 45
		_StrengthScalar ("Strength", Float) = 50
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		LOD 300

		CGPROGRAM
		#pragma surface surf Standard alpha:fade
		#pragma target 3.0

		sampler2D _MainTex;
		half4 _Color; half _Glossiness, _Metallic, _LightAngle, _StrengthScalar;
		float4 _LightDirection, _LightPosition;
		struct Input { float2 uv_MainTex; float3 worldPos; };

		void surf (Input IN, inout SurfaceOutputStandard o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			float3 toP = normalize(IN.worldPos - _LightPosition.xyz);
			float cone = dot(toP, normalize(_LightDirection.xyz + 1e-5));
			float reveal = saturate((cone - cos(radians(_LightAngle * 0.5))) * max(_StrengthScalar, 1) * 8);
			o.Albedo = c.rgb; o.Alpha = c.a * reveal;
			o.Emission = c.rgb * reveal * 0.5;
			o.Metallic = _Metallic; o.Smoothness = _Glossiness;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
