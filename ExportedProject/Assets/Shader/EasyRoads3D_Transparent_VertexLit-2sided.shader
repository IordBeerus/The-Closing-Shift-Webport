Shader "EasyRoads3D/Transparent/VertexLit-2sided" {
	Properties {
		_Color ("Main Color", Vector) = (1,1,1,1)
		_SpecColor ("Spec Color", Vector) = (1,1,1,0)
		_Emission ("Emissive Color", Vector) = (0,0,0,0)
		_Shininess ("Shininess", Range(0.1, 1)) = 0.7
		_MainTex ("Base (RGB) Trans (A)", 2D) = "white" {}
	}
	// Rebuilt surface shader (approximation of the original look).
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		LOD 300
		Cull Off
		CGPROGRAM
		#pragma surface surf BlinnPhong alpha:fade
		#pragma target 3.0

		sampler2D _MainTex; half4 _Color, _Emission; half _Shininess;
		struct Input { float2 uv_MainTex; };

		void surf (Input IN, inout SurfaceOutput o) {
			half4 c = tex2D(_MainTex, IN.uv_MainTex) * _Color;
			o.Albedo = c.rgb; o.Alpha = c.a;
			o.Emission = _Emission.rgb * c.rgb;
			o.Specular = _Shininess; o.Gloss = c.a;
		}
		ENDCG
	}
	Fallback "Diffuse"
}
