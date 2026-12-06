Shader "EasyRoads3D/ER Invisible" {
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
