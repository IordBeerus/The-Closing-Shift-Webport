Shader "Custom/UIBlur" {
	Properties {
		[Toggle(IS_BLUR_ALPHA_MASKED)] _IsAlphaMasked ("Image Alpha Masks Blur", Float) = 1
		[Toggle(IS_SPRITE_VISIBLE)] _IsSpriteVisible ("Show Image", Float) = 1
		_Radius ("Blur Radius", Range(0, 64)) = 1
		_OverlayColor ("Blurred Overlay/Opacity", Vector) = (0.5,0.5,0.5,1)
		[HideInInspector] [PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		[HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
		[HideInInspector] _Stencil ("Stencil ID", Float) = 0
		[HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
		[HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
		[HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
		[HideInInspector] _ColorMask ("Color Mask", Float) = 15
		[HideInInspector] _UseUIAlphaClip ("Use Alpha Clip", Float) = 0
	}
	// Rebuilt UI "blur" panel: dimmed, semi-transparent tint of the sprite.
	// (Screen-grab blur is unreliable on UI canvases, so the blur itself is not reproduced.)
	SubShader {
		Tags { "Queue"="Transparent" "IgnoreProjector"="True" "RenderType"="Transparent" "PreviewType"="Plane" "CanUseSpriteAtlas"="True" }
		Stencil {
			Ref [_Stencil]
			Comp [_StencilComp]
			Pass [_StencilOp]
			ReadMask [_StencilReadMask]
			WriteMask [_StencilWriteMask]
		}
		Cull Off Lighting Off ZWrite Off
		ZTest [unity_GUIZTestMode]
		Blend SrcAlpha OneMinusSrcAlpha
		ColorMask [_ColorMask]
		Pass {
			CGPROGRAM
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_local __ UNITY_UI_CLIP_RECT
			#include "UnityCG.cginc"
			#include "UnityUI.cginc"
			sampler2D _MainTex;
			float4 _MainTex_ST, _ClipRect;
			half4 _OverlayColor;
			half _IsAlphaMasked, _IsSpriteVisible;
			struct appdata_t { float4 vertex : POSITION; float4 color : COLOR; float2 texcoord : TEXCOORD0; };
			struct v2f { float4 vertex : SV_POSITION; fixed4 color : COLOR; float2 uv : TEXCOORD0; float4 world : TEXCOORD1; };
			v2f vert (appdata_t v) {
				v2f o;
				o.world = v.vertex;
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.uv = TRANSFORM_TEX(v.texcoord, _MainTex);
				o.color = v.color;
				return o;
			}
			half4 frag (v2f i) : SV_Target {
				half4 s = tex2D(_MainTex, i.uv);
				half3 rgb = _OverlayColor.rgb * 0.45;
				if (_IsSpriteVisible > 0.5) rgb *= s.rgb * i.color.rgb;
				half a = i.color.a * 0.85 * saturate(_OverlayColor.a + 0.001);
				if (_IsAlphaMasked > 0.5) a *= s.a;
			#ifdef UNITY_UI_CLIP_RECT
				a *= UnityGet2DClipping(i.world.xy, _ClipRect);
			#endif
				return half4(rgb, a);
			}
			ENDCG
		}
	}
	Fallback "UI/Default"
}
