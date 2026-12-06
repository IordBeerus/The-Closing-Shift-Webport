Shader "Hidden/ScreenSpaceSnowForward" {
	Properties {
		_Color ("Color", Vector) = (1,1,1,1)
	}
	// Rebuilt: neutral mask output.
	SubShader {
		Tags { "RenderType"="Opaque" }
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#include "UnityCG.cginc"
			float4 vert (float4 v : POSITION) : SV_POSITION { return UnityObjectToClipPos(v); }
			float4 frag () : SV_Target { return 0; }
			ENDCG
		}
	}
	Fallback Off
}
