Shader "FX/Water GrabPass" {
	Properties {
		_TintColor ("Tint Color", Vector) = (0.5,0.5,0.5,0.5)
		_MainTex ("Base Texture", 2D) = "white" {}
		_HeightTex ("Bump Texture", 2D) = "bump" {}
		_FoamTex ("Foam Texture", 2D) = "white" {}
		_CubeTex ("_CubeTex", Cube) = "white" {}
		_Refractivity ("_Refractivity", Range(0.1, 100)) = 1
		_Ambient ("_Ambient", Range(0, 1)) = 0.8
		_Shininess ("_Shininess", Range(0.1, 60)) = 1
		_SpecColor ("Spec Color", Vector) = (0.5,0.5,0.5,0.5)
		_Displacement ("_Displacement", Range(0, 2)) = 1
		_DisplacementTiling ("_DisplacementTiling", Range(0.1, 4)) = 1
		_InvFade ("_InvFade", Range(0.05, 5)) = 1
		_InvFadeFoam ("_InvFadeFoam", Range(0.05, 5)) = 1
		_FresnelPower ("_FresnelPower", Range(0.1, 10)) = 2
		_ColorTextureOverlay ("_ColorTextureOverlay", Range(0, 1)) = 0.75
		_WorldLightDir ("_WorldLightDir", Vector) = (0,0,0,1)
		_Speed ("_Speed", Range(0, 10)) = 0.8
	}
	// Rebuilt simple refractive water.
	SubShader {
		Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
		GrabPass { "_WaterGrab" }
		Pass {
			ZWrite Off
			Cull Off
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_fog
			#include "UnityCG.cginc"
			sampler2D _WaterGrab, _MainTex, _HeightTex;
			samplerCUBE _CubeTex;
			float4 _MainTex_ST, _HeightTex_ST;
			half4 _TintColor, _SpecColor;
			half _Refractivity, _Ambient, _FresnelPower, _ColorTextureOverlay, _Speed, _Shininess;
			struct v2f { float4 pos : SV_POSITION; float4 grab : TEXCOORD0; float2 uv : TEXCOORD1; float3 wpos : TEXCOORD2; float3 wn : TEXCOORD3; UNITY_FOG_COORDS(4) };
			v2f vert (appdata_base v) {
				v2f o;
				o.pos = UnityObjectToClipPos(v.vertex);
				o.grab = ComputeGrabScreenPos(o.pos);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.wpos = mul(unity_ObjectToWorld, v.vertex).xyz;
				o.wn = UnityObjectToWorldNormal(v.normal);
				UNITY_TRANSFER_FOG(o, o.pos);
				return o;
			}
			half4 frag (v2f i) : SV_Target {
				float t = _Time.x * _Speed;
				half2 h1 = tex2D(_HeightTex, i.uv * _HeightTex_ST.xy + float2(t, t * 0.7)).rg;
				half2 h2 = tex2D(_HeightTex, i.uv * _HeightTex_ST.xy * 0.7 - float2(t * 0.6, t)).rg;
				half2 n = (h1 + h2 - 1);
				float4 g = i.grab;
				g.xy += n * _Refractivity * 0.002 * g.w;
				half3 refr = tex2Dproj(_WaterGrab, UNITY_PROJ_COORD(g)).rgb;
				half3 col = lerp(refr, refr * _TintColor.rgb, saturate(_TintColor.a + 0.3));
				col = lerp(col, tex2D(_MainTex, i.uv).rgb * _TintColor.rgb, _ColorTextureOverlay);
				float3 v = normalize(_WorldSpaceCameraPos - i.wpos);
				float3 wn = normalize(i.wn + float3(n.x, 0, n.y) * 0.3);
				half f = pow(1 - saturate(dot(v, wn)), max(_FresnelPower, 0.1));
				half3 refl = texCUBE(_CubeTex, reflect(-v, wn)).rgb;
				col = lerp(col, refl, f * 0.6) + _Ambient * 0.05;
				UNITY_APPLY_FOG(i.fogCoord, col);
				return half4(col, 1);
			}
			ENDCG
		}
	}
	Fallback Off
}
