Shader "Bakery/Skybox" {
	Properties {
		_Tint ("Tint Color", Vector) = (0.5,0.5,0.5,0.5)
		_Exposure ("Exposure", Float) = 1
		_MatrixRight ("Right", Vector) = (1,0,0,0)
		_MatrixUp ("Up", Vector) = (0,1,0,0)
		_MatrixForward ("Forward", Vector) = (0,0,1,0)
		[NoScaleOffset] _Tex ("Cubemap   (HDR)", Cube) = "white" {}
		_NoTexture ("No texture", Float) = 0
		_Hemispherical ("Hemispherical", Float) = 0
	}
	// Rebuilt cubemap skybox.
	SubShader {
		Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
		Cull Off ZWrite Off
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			samplerCUBE _Tex;
			half4 _Tint;
			half _Exposure, _NoTexture;
			float4 _MatrixRight, _MatrixUp, _MatrixForward;
			struct v2f { float4 pos : SV_POSITION; float3 dir : TEXCOORD0; };
			v2f vert (float4 v : POSITION) { v2f o; o.pos = UnityObjectToClipPos(v); o.dir = v.xyz; return o; }
			half4 frag (v2f i) : SV_Target {
				float3 d = i.dir;
				if (dot(_MatrixRight.xyz, _MatrixRight.xyz) > 0.01)
					d = float3(dot(d, _MatrixRight.xyz), dot(d, _MatrixUp.xyz), dot(d, _MatrixForward.xyz));
				half3 c = _NoTexture > 0.5 ? half3(1,1,1) : texCUBE(_Tex, d).rgb;
				return half4(c * _Tint.rgb * max(_Exposure, 0.0001), 1);
			}
			ENDCG
		}
	}
	Fallback Off
}
