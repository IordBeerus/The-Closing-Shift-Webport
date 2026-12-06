Shader "Hidden/Lux Water/WaterMask" {
	Properties {
		[Header(Tessellation)] _LuxWater_EdgeLength ("Edge Length", Range(4, 100)) = 50
		_LuxWaterMask_Extrusion ("Extrusion", Float) = 0.1
		_LuxWater_Phong ("Phong Strengh", Range(0, 1)) = 0.5
		_LuxWater_MeshScale ("MeshScale", Float) = 1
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
