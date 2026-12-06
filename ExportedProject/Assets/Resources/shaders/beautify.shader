Shader "Hidden/Kronnect/Beautify/Beautify" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		_OverlayTex ("Overlay (RGB)", 2D) = "black" {}
		_DoFTex ("DoF (RGBA)", any) = "black" {}
		_Sharpen ("Sharpen Data", Vector) = (2.5,0.035,0.5,1)
		_FXData ("FX Additional Data", Vector) = (0.5,0.5,0,1)
		_ColorBoost ("Color Boost Data", Vector) = (1.1,1.1,0.08,0)
		_Dither ("Dither Data", Vector) = (5,0,0,1)
		_FXColor ("FXColor Color", Vector) = (1,1,1,0)
		_TintColor ("Tint Color Color", Vector) = (1,1,1,0)
		_Vignetting ("Vignetting", Vector) = (0.3,0.3,0.3,0.05)
		_VignettingAspectRatio ("Vignetting Aspect Ratio", Float) = 1
		_VignettingMask ("Mask Texture (A)", 2D) = "white" {}
		_Frame ("Frame Data", Vector) = (50,50,50,0)
		_FrameMask ("Mask Texture (A)", 2D) = "white" {}
		_Outline ("Outline", Vector) = (0,0,0,0.8)
		_OutlineIntensityMultiplier ("Outline Intensity Multiplier", Float) = 1
		_Dirt ("Dirt Data", Vector) = (0.5,0.5,0.5,0.5)
		_Bloom ("Bloom Data", Vector) = (0.5,0,0,1)
		_BloomTex ("BloomTex (RGBA)", any) = "black" {}
		_BloomWeights ("Bloom Weights", Vector) = (0.35,0.55,0.7,0.8)
		_BloomWeights2 ("Bloom Weights 2", Vector) = (0.35,0.55,0.7,0.8)
		_BloomTint ("Bloom Tint", Vector) = (1,1,1,0)
		_ScreenLum ("Luminance Tex (RGBA)", any) = "black" {}
		_CompareParams ("Compare Params", Vector) = (0.7853982,0.001,0,0)
		_AFTint ("Anamorphic Flares Tint", Vector) = (1,1,1,0)
		_BokehData ("Bokeh Data", Vector) = (10,1,0,1)
		_DepthTexture ("Depth (RGBA)", 2D) = "black" {}
		_DofExclusionTexture ("DoF Exclusion (R)", 2D) = "white" {}
		_BokehData2 ("Bokeh Data 2", Vector) = (1000,4,0,0)
		_BokehData3 ("Bokeh Data 3", Vector) = (1000,100000,0,1)
		_EyeAdaptation ("Eye Adaptation Data", Vector) = (0.1,2,0.7,1)
		_Purkinje ("Purkinje Data", Vector) = (1,0.15,0,1)
		_BloomDepthThreshold ("Bloom Depth Threshold", Float) = 0
		_BloomNearThreshold ("Bloom Near Threshold", Float) = 0
		_FlareTex ("Sun Flare texture", 2D) = "black" {}
		_SunPos ("SF Screen Position", Vector) = (0.5,0.5,0,0)
		_SunPosRightEye ("SF Screen Position Right Eye", Vector) = (0.5,0.5,0,0)
		_SunData ("SunFlares Sun Data", Vector) = (0.1,0.05,3.5,0.13)
		_SunCoronaRays1 ("SunFlares Corona Rays 1 Data", Vector) = (0.02,12,0.001,0)
		_SunCoronaRays2 ("SunFlares Corona Rays 2 Data", Vector) = (0.05,12,0.1,0)
		_SunGhosts1 ("SunFlares Ghosts 1 Data", Vector) = (0,0.03,0.6,0.06)
		_SunGhosts2 ("SunFlares Ghosts 2 Data", Vector) = (0,0.1,0.2,0.03)
		_SunGhosts3 ("SunFlares Ghosts 3 Data", Vector) = (0,0.25,0.4,0.025)
		_SunGhosts4 ("SunFlares Ghosts 4 Data", Vector) = (0,0.5,0.3,0.04)
		_SunTint ("Sun Flare Tint Color", Vector) = (1,1,1,1)
		_SunHalo ("SunFlares Halo Data", Vector) = (0.22,15.1415,1,1)
		_CompareTex ("Compare Image (RGB)", any) = "black" {}
		_BlurScale ("Blur Scale", Float) = 1
		_LUTTex ("Lut Texture (RGB)", 2D) = "white" {}
		_AntialiasData ("Antialias Data", Vector) = (5,0.001,0,1)
		_HardLight ("HardLight Data", Vector) = (0,0,0,1)
		_ChromaticAberrationData ("ChromaticAberrationData", Vector) = (0,0,0,1)
	}
	// Rebuilt image effect. Missing passes are safe pass-throughs.
	SubShader {
		Cull Off ZWrite Off ZTest Always
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				float2 t = _MainTex_TexelSize.xy;
				half4 c0 = tex2D(_MainTex, i.uv);
				half3 c = c0.rgb;
				const half3 L = half3(0.299, 0.587, 0.114);
				half lumaM = dot(c, L);
				half lumaN = dot(tex2D(_MainTex, i.uv + float2(0, t.y)).rgb, L);
				half lumaS = dot(tex2D(_MainTex, i.uv - float2(0, t.y)).rgb, L);
				half lumaE = dot(tex2D(_MainTex, i.uv + float2(t.x, 0)).rgb, L);
				half lumaW = dot(tex2D(_MainTex, i.uv - float2(t.x, 0)).rgb, L);
				half maxL = max(max(lumaN, lumaS), max(lumaE, lumaW));
				half minL = min(min(lumaN, lumaS), min(lumaE, lumaW));
				half lumaPower = 2 * lumaM - minL - maxL;
				half lumaAtten = saturate(_Sharpen.w / (maxL - minL + 0.0001));
				c *= 1 + clamp(lumaPower * lumaAtten * _Sharpen.x, -_Sharpen.z, _Sharpen.z);
				half maxC = max(c.r, max(c.g, c.b));
				half minC = min(c.r, min(c.g, c.b));
				half sat = saturate(maxC - minC);
				c *= 1 + _ColorBoost.z * (1 - sat) * (c - dot(c, L));
				c = (c - 0.5) * _ColorBoost.y + 0.5;
				c *= _ColorBoost.x;
				c = max(c, 0);
			#if BEAUTIFY_LUT
				{
					half n = _LUTTex_TexelSize.w;
					half3 g = saturate(LinearToGammaSpace(c));
					half b = g.b * (n - 1);
					half sh = floor(b);
					float2 uv = (g.rg * (n - 1) + 0.5) * _LUTTex_TexelSize.xy;
					uv.x += sh / n;
					half3 a1 = tex2D(_LUTTex, uv).rgb;
					half3 a2 = tex2D(_LUTTex, uv + float2(1.0 / n, 0)).rgb;
					c = GammaToLinearSpace(lerp(a1, a2, b - sh));
				}
			#endif
				c = lerp(c, c * _TintColor.rgb, _TintColor.a);
			#if BEAUTIFY_VIGNETTING || BEAUTIFY_VIGNETTING_MASK
				{
					float2 vd = float2(i.uv.x - 0.5, (i.uv.y - 0.5) * _VignettingAspectRatio);
					half v = smoothstep(0.05, 0.55, dot(vd, vd) * 2) * 0.85;
					c = lerp(c, dot(c, L) * _Vignetting.rgb, v);
				}
			#endif
				return half4(c, c0.a);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
		Pass {
			CGPROGRAM
			#pragma vertex vert_img
			#pragma fragment frag
			#pragma target 3.0
			#include "UnityCG.cginc"
			sampler2D _MainTex;
			float4 _MainTex_TexelSize;
			#pragma multi_compile __ BEAUTIFY_LUT
			#pragma multi_compile __ BEAUTIFY_VIGNETTING BEAUTIFY_VIGNETTING_MASK
			half4 _Sharpen, _ColorBoost, _TintColor, _Vignetting;
			half _VignettingAspectRatio;
			sampler2D _LUTTex;
			float4 _LUTTex_TexelSize;
			float4 frag (v2f_img i) : SV_Target {
				return tex2D(_MainTex, i.uv);
			}
			ENDCG
		}
	}
	Fallback Off
}
