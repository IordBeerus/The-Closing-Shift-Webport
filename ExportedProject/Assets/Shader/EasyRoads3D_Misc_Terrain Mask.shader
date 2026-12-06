Shader "EasyRoads3D/Misc/Terrain Mask" {
	Properties {
	}
	// Rebuilt: draws nothing visible.
	SubShader {
		Tags { "RenderType"="Opaque" "Queue"="Geometry" }
		Pass {
			ZWrite Off ColorMask 0
		}
	}
	Fallback Off
}
