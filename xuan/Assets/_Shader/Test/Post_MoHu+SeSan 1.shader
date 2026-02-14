// Made with Amplify Shader Editor
// Available at the Unity Asset Store - http://u3d.as/y3X 
Shader "Post/Post_MoHu+SeSan"
{
	Properties
	{
		_Float8("UV2的U控制模糊强度。V控制色散混合度", Float) = 0
		[KeywordEnum(X8,X16,X21,X26)] _Numberofsamples("偏移次数", Float) = 0
		[Enum(ON,0,OFF,1)]_Float5("是否加上曲线控制（UV2_U）", Float) = 1
		_U("U方向中心偏移", Range( 0 , 1)) = 0.5
		_V("V方向中心偏移", Range( 0 , 1)) = 0.5
		_blur("blur", Float) = 0
		_mask("mask", 2D) = "white" {}
		_mask_Scale("mask_Scale", Range( 0 , 1)) = 0
		_Float6("色散占比", Range( 0 , 1)) = 0.5
		[Enum(ON,0,OFF,1)]_Float7("色散占比控制是否加上曲线控制（UV2_V）", Float) = 1
	}
	
	SubShader
	{
		Tags { "RenderType"="Opaque" }
	LOD 100

		CGINCLUDE
		#pragma target 3.0
		ENDCG
		Blend Off
		Cull Back
		ColorMask RGBA
		ZWrite Off
		ZTest Always
		Offset 0 , 0
		
		GrabPass{ "_GrabScreen_1" }

		Pass
		{
			Name "Unlit"
			Tags { "LightMode"="ForwardBase" }
			CGPROGRAM

			#if defined(UNITY_STEREO_INSTANCING_ENABLED) || defined(UNITY_STEREO_MULTIVIEW_ENABLED)
			#define ASE_DECLARE_SCREENSPACE_TEXTURE(tex) UNITY_DECLARE_SCREENSPACE_TEXTURE(tex);
			#else
			#define ASE_DECLARE_SCREENSPACE_TEXTURE(tex) UNITY_DECLARE_SCREENSPACE_TEXTURE(tex)
			#endif

			#ifndef UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX
			#define UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(input)
			#endif
			#pragma vertex vert
			#pragma fragment frag
			#pragma multi_compile_instancing
			#include "UnityCG.cginc"
			#pragma shader_feature _NUMBEROFSAMPLES_X8 _NUMBEROFSAMPLES_X16 _NUMBEROFSAMPLES_X21 _NUMBEROFSAMPLES_X26

			// 声明全局变量
			uniform float _Float8;
			ASE_DECLARE_SCREENSPACE_TEXTURE( _GrabScreen_1 )
			uniform half _U;
			uniform half _V;
			uniform half _blur;
			uniform float _Float5;
			uniform float _Float6;
			uniform float _Float7;
			uniform sampler2D _mask;
			uniform half _mask_Scale;

			// 替换为Unity官方标准抓屏坐标计算（彻底修复Y轴翻转）
			inline float4 ASE_ComputeGrabScreenPos( float4 pos )
			{
				float4 o = ComputeGrabScreenPos(pos);
				#if UNITY_UV_STARTS_AT_TOP
				o.y = 1.0 - o.y; // 强制修正DX11等平台的Y轴翻转
				#endif
				return o;
			}

			struct appdata
			{
				float4 vertex : POSITION;
				float4 color : COLOR;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				float4 ase_texcoord1 : TEXCOORD1;
			};
			
			struct v2f
			{
				float4 vertex : SV_POSITION;
				UNITY_VERTEX_INPUT_INSTANCE_ID
				UNITY_VERTEX_OUTPUT_STEREO
				float4 ase_texcoord : TEXCOORD0; // 抓屏坐标
				float4 ase_texcoord1 : TEXCOORD1; // UV2
			};
			
			v2f vert ( appdata v )
			{
				v2f o;
				UNITY_SETUP_INSTANCE_ID(v);
				UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
				UNITY_TRANSFER_INSTANCE_ID(v, o);

				// 标准顶点变换+抓屏坐标计算
				o.vertex = UnityObjectToClipPos(v.vertex);
				o.ase_texcoord = ASE_ComputeGrabScreenPos(o.vertex);
				o.ase_texcoord1 = v.ase_texcoord1;

				return o;
			}
			
			fixed4 frag (v2f i ) : SV_Target
			{
				UNITY_SETUP_INSTANCE_ID(i);
				UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
				fixed4 finalColor;

				// 标准化抓屏坐标（透视除法）
				float4 ase_grabScreenPosNorm = i.ase_texcoord / i.ase_texcoord.w;
				// 最终采样UV（已修复Y轴，无需再改）
				float2 appendResult104 = ase_grabScreenPosNorm.xy;

				// 以下是原效果逻辑，完全未动
				float4 screenColor181 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,appendResult104);
				float4 screenColor192 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,appendResult104);
				float2 appendResult35 = (float2(_U , _V));
				float4 uv1212 = i.ase_texcoord1;
				uv1212.xy = i.ase_texcoord1.xy * float2( 1,1 ) + float2( 0,0 );
				float lerpResult214 = lerp( uv1212.x , 0.0 , _Float5);
				float2 temp_output_38_0 = ( ( appendResult104 - appendResult35 ) * float2( 0.01,0.01 ) * ( _blur + lerpResult214 ) );
				float2 temp_output_39_0 = ( appendResult104 - temp_output_38_0 );
				float4 screenColor193 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_39_0);
				float2 temp_output_40_0 = ( temp_output_39_0 - temp_output_38_0 );
				float4 screenColor194 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_40_0);
				float3 appendResult195 = (float3(screenColor192.r , screenColor193.g , screenColor194.b));
				float4 screenColor26 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,appendResult104);
				float4 screenColor109 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_39_0);
				float4 screenColor110 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_40_0);
				float2 temp_output_41_0 = ( temp_output_40_0 - temp_output_38_0 );
				float4 screenColor111 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_41_0);
				float2 temp_output_42_0 = ( temp_output_41_0 - temp_output_38_0 );
				float4 screenColor112 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_42_0);
				float2 temp_output_43_0 = ( temp_output_42_0 - temp_output_38_0 );
				float4 screenColor113 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_43_0);
				float2 temp_output_45_0 = ( temp_output_43_0 - temp_output_38_0 );
				float4 screenColor114 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_45_0);
				float2 temp_output_47_0 = ( temp_output_45_0 - temp_output_38_0 );
				float4 screenColor115 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_47_0);
				float4 temp_output_58_0 = ( screenColor26 + screenColor109 + screenColor110 + screenColor111 + screenColor112 + screenColor113 + screenColor114 + screenColor115 );
				float2 temp_output_44_0 = ( temp_output_47_0 - temp_output_38_0 );
				float2 myVarName123 = temp_output_38_0;
				float2 temp_output_46_0 = ( temp_output_44_0 - myVarName123 );
				float2 temp_output_129_0 = ( temp_output_46_0 - myVarName123 );
				float2 temp_output_130_0 = ( temp_output_129_0 - myVarName123 );
				float2 temp_output_131_0 = ( temp_output_130_0 - myVarName123 );
				float2 temp_output_132_0 = ( temp_output_131_0 - myVarName123 );
				float2 temp_output_144_0 = ( temp_output_132_0 - myVarName123 );
				float2 temp_output_145_0 = ( temp_output_144_0 - myVarName123 );
				float4 screenColor143 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_145_0);
				float4 screenColor116 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_44_0);
				float4 screenColor117 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_46_0);
				float4 screenColor125 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_129_0);
				float4 screenColor126 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_130_0);
				float4 screenColor127 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_131_0);
				float4 screenColor128 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_132_0);
				float4 screenColor142 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_144_0);
				float4 temp_output_134_0 = ( temp_output_58_0 + ( screenColor143 + screenColor116 + screenColor117 + screenColor125 + screenColor126 + screenColor127 + screenColor128 + screenColor142 ) );
				float2 temp_output_152_0 = ( temp_output_145_0 - myVarName123 );
				float4 screenColor147 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_152_0);
				float2 temp_output_153_0 = ( temp_output_152_0 - myVarName123 );
				float4 screenColor148 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_153_0);
				float2 temp_output_154_0 = ( temp_output_153_0 - myVarName123 );
				float4 screenColor149 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_154_0);
				float2 temp_output_155_0 = ( temp_output_154_0 - myVarName123 );
				float4 screenColor151 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_155_0);
				float2 temp_output_156_0 = ( temp_output_155_0 - myVarName123 );
				float4 screenColor150 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_156_0);
				float4 temp_output_157_0 = ( temp_output_134_0 + ( screenColor147 + screenColor148 + screenColor149 + screenColor151 + screenColor150 ) );
				float2 temp_output_173_0 = ( temp_output_156_0 - myVarName123 );
				float4 screenColor168 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_173_0);
				float2 temp_output_172_0 = ( temp_output_173_0 - myVarName123 );
				float4 screenColor167 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_172_0);
				float2 temp_output_171_0 = ( temp_output_172_0 - myVarName123 );
				float4 screenColor166 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_171_0);
				float2 temp_output_170_0 = ( temp_output_171_0 - myVarName123 );
				float4 screenColor165 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,temp_output_170_0);
				float4 screenColor164 = UNITY_SAMPLE_SCREENSPACE_TEXTURE(_GrabScreen_1,( temp_output_170_0 - myVarName123 ));
				#if defined(_NUMBEROFSAMPLES_X8)
				float4 staticSwitch174 = ( temp_output_58_0 / 8.0 );
				#elif defined(_NUMBEROFSAMPLES_X16)
				float4 staticSwitch174 = ( temp_output_134_0 / 16.0 );
				#elif defined(_NUMBEROFSAMPLES_X21)
				float4 staticSwitch174 = ( temp_output_157_0 / 21.0 );
				#elif defined(_NUMBEROFSAMPLES_X26)
				float4 staticSwitch174 = ( ( temp_output_157_0 + ( screenColor168 + screenColor167 + screenColor166 + screenColor165 + screenColor164 ) ) / 26.0 );
				#else
				float4 staticSwitch174 = ( temp_output_58_0 / 8.0 );
				#endif
				float4 uv1220 = i.ase_texcoord1;
				uv1220.xy = i.ase_texcoord1.xy * float2( 1,1 ) + float2( 0,0 );
				float lerpResult221 = lerp( uv1220.y , 0.0 , _Float7);
				float4 lerpResult180 = lerp( float4( appendResult195 , 0.0 ) , staticSwitch174 , ( _Float6 + lerpResult221 ));
				float4 lerpResult224 = lerp( screenColor181 , lerpResult180 , ( tex2D( _mask, appendResult104 ).r * _mask_Scale ));
				
				finalColor = lerpResult224;
				return finalColor;
			}
			ENDCG
		}
	}
	CustomEditor "ASEMaterialInspector"
}