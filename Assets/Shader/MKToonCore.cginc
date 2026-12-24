#ifndef MK_TOON_CORE_INCLUDED
#define MK_TOON_CORE_INCLUDED

#include "UnityCG.cginc"
#include "Lighting.cginc"
#include "AutoLight.cginc"

sampler2D _AlbedoMap;
float4 _AlbedoMap_ST;
half4 _AlbedoColor;
half _AlbedoMapIntensity;
half _AlphaCutoff;

sampler2D _NormalMap;
float4 _NormalMap_ST;
half _NormalMapIntensity;

sampler2D _EmissionMap;
half4 _EmissionColor;

sampler2D _SpecularMap;
half4 _SpecularColor;
half _Smoothness;
half _SpecularIntensity;

sampler2D _DiffuseRamp;
half _Light;
half _DiffuseSmoothness;
half _DiffuseThresholdOffset;
half _LightBands;
half _LightBandsScale;
half _LightThreshold;
half _WrappedLighting;
half _IndirectFade;
half _ReceiveShadows;

half4 _GoochBrightColor;
half4 _GoochDarkColor;
half _GoochRampIntensity;

half _Contrast;
half _Saturation;
half _Brightness;

half _Rim;
half _RimSize;
half4 _RimColor;
half4 _RimBrightColor;
half4 _RimDarkColor;
half _RimSmoothness;

half _Iridescence;
half _IridescenceSize;
half4 _IridescenceColor;
half _IridescenceSmoothness;

half _VertexAnimation;
half _VertexAnimationStutter;
half _VertexAnimationIntensity;
float4 _VertexAnimationFrequency;

half _Dissolve;
sampler2D _DissolveMap;
half _DissolveMapScale;
half _DissolveAmount;
half _DissolveBorderSize;
half4 _DissolveBorderColor;

half _Outline;
half _OutlineSize;
half4 _OutlineColor;
half _OutlineNoise;
half _OutlineFadeMin;
half _OutlineFadeMax;

half _Metallic;
half _Roughness;
half _OcclusionMapIntensity;
sampler2D _OcclusionMap;

inline float3 MKApplyVertexAnimation(float3 posOS, float3 normalOS)
{
    #if defined(_MK_VERTEX_ANIMATION_SINE) || defined(_MK_VERTEX_ANIMATION_PULSE) || defined(_MK_VERTEX_ANIMATION_NOISE)
        float t = _Time.y;
        #ifdef _MK_VERTEX_ANIMATION_STUTTER
            t = floor(t * 8.0) / 8.0;
        #endif
        float3 freq = _VertexAnimationFrequency.xyz;
        float3 wave = sin(posOS * freq + t * freq);
        #ifdef _MK_VERTEX_ANIMATION_NOISE
            float n = frac(sin(dot(posOS.xyz, float3(12.9898, 78.233, 37.719))) * 43758.5453) * 2.0 - 1.0;
            posOS += normalOS * (n * sin(t * freq.x) * _VertexAnimationIntensity);
        #else
            posOS += normalOS * ((wave.x + wave.y + wave.z) * 0.3333 * _VertexAnimationIntensity);
        #endif
    #endif
    return posOS;
}

inline half MKApplyCelLight(half ndl, half atten)
{
    half l = saturate(ndl) * atten;
    #if defined(_MK_LIGHT_CEL)
        half sm = max(0.001, _DiffuseSmoothness * 0.5);
        return smoothstep(_LightThreshold - sm, _LightThreshold + sm, l);
    #elif defined(_MK_LIGHT_BANDED)
        half bands = max(2.0, floor(_LightBands));
        return floor(l * bands) / (bands - 1.0);
    #elif defined(_MK_LIGHT_RAMP)
        return tex2D(_DiffuseRamp, float2(l, 0.5)).r;
    #else
        if (_Light > 0.5 && _Light < 1.5)
        {
            half sm = max(0.001, _DiffuseSmoothness * 0.5);
            return smoothstep(_LightThreshold - sm, _LightThreshold + sm, l);
        }
        return l;
    #endif
}

struct MKAppdata
{
    float4 vertex : POSITION;
    float3 normal : NORMAL;
    float4 tangent : TANGENT;
    float2 uv : TEXCOORD0;
    half4 color : COLOR;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

struct MKV2F
{
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    float3 worldNormal : TEXCOORD1;
    float3 worldPos : TEXCOORD2;
    half4 color : COLOR;
    UNITY_SHADOW_COORDS(3)
    UNITY_FOG_COORDS(4)
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

MKV2F MKVertBase(MKAppdata v)
{
    MKV2F o;
    UNITY_INITIALIZE_OUTPUT(MKV2F, o);
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

    float3 posOS = MKApplyVertexAnimation(v.vertex.xyz, v.normal);
    o.pos = UnityObjectToClipPos(float4(posOS, 1.0));
    o.uv = TRANSFORM_TEX(v.uv, _AlbedoMap);
    o.worldNormal = UnityObjectToWorldNormal(v.normal);
    o.worldPos = mul(unity_ObjectToWorld, float4(posOS, 1.0)).xyz;
    o.color = v.color;
    UNITY_TRANSFER_SHADOW(o, v.uv);
    UNITY_TRANSFER_FOG(o, o.pos);
    return o;
}

half4 MKFragBase(MKV2F i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);

    half4 albedo = _AlbedoColor;
    #ifdef _MK_ALBEDO_MAP
        half4 tex = tex2D(_AlbedoMap, i.uv);
        albedo.rgb *= lerp(half3(1, 1, 1), tex.rgb, _AlbedoMapIntensity);
        albedo.a *= tex.a;
    #else
        half4 tex = tex2D(_AlbedoMap, i.uv);
        albedo.rgb *= lerp(half3(1, 1, 1), tex.rgb, _AlbedoMapIntensity);
        albedo.a *= tex.a;
    #endif

    #ifdef MK_TOON_PARTICLES
        albedo *= i.color;
    #endif

    #ifdef _MK_ALPHA_CLIPPING
        clip(albedo.a - _AlphaCutoff);
    #endif

    #if defined(_MK_DISSOLVE_DEFAULT) || defined(_MK_DISSOLVE_BORDER_COLOR) || defined(_MK_DISSOLVE_BORDER_RAMP)
        half dissolveSample = tex2D(_DissolveMap, i.uv * _DissolveMapScale).r;
        half dissolveDelta = dissolveSample - _DissolveAmount;
        clip(dissolveDelta);
    #endif

    float3 N = normalize(i.worldNormal);
    float3 V = normalize(UnityWorldSpaceViewDir(i.worldPos));
    float3 L = normalize(UnityWorldSpaceLightDir(i.worldPos));
    half NdotV = saturate(dot(N, V));

    half NdotL = dot(N, L);
    #ifdef _MK_WRAPPED_DIFFUSE
        NdotL = NdotL * 0.5 + 0.5;
    #else
        NdotL = saturate(NdotL);
    #endif

    UNITY_LIGHT_ATTENUATION(atten, i, i.worldPos);
    half shadowFactor = lerp(1.0, atten, saturate(_ReceiveShadows));
    half toonDiff = MKApplyCelLight(NdotL, shadowFactor);

    half3 gooch = lerp(_GoochDarkColor.rgb, _GoochBrightColor.rgb, toonDiff);
    half3 lightCol = _LightColor0.rgb;
    half3 ambient = half3(0, 0, 0);
    #ifdef _MK_ENVIRONMENT_REFLECTIONS_AMBIENT
        ambient = ShadeSH9(half4(N, 1.0)) * _IndirectFade;
    #else
        ambient = ShadeSH9(half4(N, 1.0)) * (_IndirectFade * 0.5);
    #endif

    half3 col = albedo.rgb * (gooch * max(lightCol, half3(0.35, 0.35, 0.35)) + ambient * 0.5);

    #ifdef _MK_SPECULAR_ISOTROPIC
        float3 H = normalize(L + V);
        half NdotH = saturate(dot(N, H));
        half specPow = exp2(lerp(2.0, 9.0, saturate(_Smoothness)));
        half spec = pow(NdotH, specPow);
        spec = smoothstep(0.45, 0.55, spec) * _SpecularIntensity;
        col += _SpecularColor.rgb * lightCol * spec * toonDiff;
    #endif

    // Rim lighting (either keyword or runtime _Rim property set via MK.Toon.Properties)
    #if defined(_MK_RIM_DEFAULT) || defined(_MK_RIM_SPLIT)
        half rimExp = max(0.25, 5.5 - _RimSize);
        half rimFactor = smoothstep(0.35, 0.65, pow(1.0 - NdotV, rimExp));
        col = lerp(col, col + _RimColor.rgb * _RimColor.a, rimFactor);
    #else
        if (_Rim > 0.5)
        {
            half rimExp = max(0.25, 5.5 - _RimSize);
            half rimFactor = smoothstep(0.35, 0.65, pow(1.0 - NdotV, rimExp));
            col = lerp(col, col + _RimColor.rgb * _RimColor.a, rimFactor);
        }
    #endif

    // Iridescence (PlayerRenderer uses both _IRIDESCENCE_ON and _MK_IRIDESCENCE_DEFAULT)
    #if defined(_MK_IRIDESCENCE_DEFAULT) || defined(_IRIDESCENCE_ON)
        half iriExp = max(0.25, 4.0 - _IridescenceSize * 2.0);
        half iriFactor = saturate(pow(1.0 - NdotV, iriExp));
        col = lerp(col, _IridescenceColor.rgb, iriFactor * _IridescenceColor.a);
    #else
        if (_Iridescence > 0.5 && _IridescenceColor.a > 0.001)
        {
            half iriExp = max(0.25, 4.0 - _IridescenceSize * 2.0);
            half iriFactor = saturate(pow(1.0 - NdotV, iriExp));
            col = lerp(col, _IridescenceColor.rgb, iriFactor * _IridescenceColor.a);
        }
    #endif

    // Emission
    #if defined(_MK_EMISSION) || defined(_MK_EMISSION_MAP)
        #ifdef _MK_EMISSION_MAP
            col += tex2D(_EmissionMap, i.uv).rgb * _EmissionColor.rgb;
        #else
            col += _EmissionColor.rgb;
        #endif
    #else
        col += _EmissionColor.rgb * tex2D(_EmissionMap, i.uv).rgb;
    #endif

    #if defined(_MK_DISSOLVE_BORDER_COLOR) || defined(_MK_DISSOLVE_BORDER_RAMP)
        half border = 1.0 - step(_DissolveBorderSize, dissolveDelta);
        col = lerp(col, _DissolveBorderColor.rgb, border);
    #endif

    // Basic contrast/saturation/brightness grading
    col = (col - 0.5) * _Contrast + 0.5;
    half luma = dot(col, half3(0.299, 0.587, 0.114));
    col = lerp(half3(luma, luma, luma), col, _Saturation) * _Brightness;

    UNITY_APPLY_FOG(i.fogCoord, col);
    return half4(max(col, half3(0, 0, 0)), albedo.a);
}

struct MKOutlineV2F
{
    float4 pos : SV_POSITION;
    float2 uv : TEXCOORD0;
    UNITY_FOG_COORDS(1)
    UNITY_VERTEX_INPUT_INSTANCE_ID
    UNITY_VERTEX_OUTPUT_STEREO
};

MKOutlineV2F MKVertOutline(MKAppdata v)
{
    MKOutlineV2F o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

    o.uv = TRANSFORM_TEX(v.uv, _AlbedoMap);
    float3 posOS = MKApplyVertexAnimation(v.vertex.xyz, v.normal);

    if (_OutlineSize <= 0.0001)
    {
        o.pos = float4(0, 0, 0, 0);
        UNITY_TRANSFER_FOG(o, o.pos);
        return o;
    }

    float sizeScale = _OutlineSize;
    #ifdef _MK_OUTLINE_NOISE
        float noise = sin(dot(posOS, float3(12.9898, 78.233, 37.719))) * 0.5 + 0.5;
        sizeScale *= lerp(1.0, 1.0 + _OutlineNoise * 0.35, noise);
    #endif

    #if defined(_MK_OUTLINE_HULL_CLIP)
        float4 clipPos = UnityObjectToClipPos(float4(posOS, 1.0));
        float3 clipNormal = mul((float3x3)UNITY_MATRIX_VP, UnityObjectToWorldNormal(v.normal));
        float2 normXY = normalize(clipNormal.xy + float2(1e-5, 1e-5));
        float2 aspect = float2(_ScreenParams.y / max(_ScreenParams.x, 1.0), 1.0);
        float wClamp = clamp(clipPos.w, max(0.1, _OutlineFadeMin), max(2.0, _OutlineFadeMax * 12.0));
        clipPos.xy += normXY * aspect * (sizeScale * 0.00012 * wClamp);
        o.pos = clipPos;
    #else
        if (_Outline > 2.5)
        {
            float4 clipPos = UnityObjectToClipPos(float4(posOS, 1.0));
            float3 clipNormal = mul((float3x3)UNITY_MATRIX_VP, UnityObjectToWorldNormal(v.normal));
            float2 normXY = normalize(clipNormal.xy + float2(1e-5, 1e-5));
            float2 aspect = float2(_ScreenParams.y / max(_ScreenParams.x, 1.0), 1.0);
            float wClamp = clamp(clipPos.w, max(0.1, _OutlineFadeMin), max(2.0, _OutlineFadeMax * 12.0));
            clipPos.xy += normXY * aspect * (sizeScale * 0.00012 * wClamp);
            o.pos = clipPos;
        }
        else
        {
            posOS += normalize(v.normal) * (sizeScale * 0.00045);
            o.pos = UnityObjectToClipPos(float4(posOS, 1.0));
        }
    #endif

    UNITY_TRANSFER_FOG(o, o.pos);
    return o;
}

half4 MKFragOutline(MKOutlineV2F i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    #ifdef _MK_ALPHA_CLIPPING
        half a = tex2D(_AlbedoMap, i.uv).a * _AlbedoColor.a;
        clip(a - _AlphaCutoff);
    #endif
    half4 col = _OutlineColor;
    UNITY_APPLY_FOG(i.fogCoord, col);
    return col;
}

struct MKShadowV2F
{
    V2F_SHADOW_CASTER;
    float2 uv : TEXCOORD1;
    UNITY_VERTEX_INPUT_INSTANCE_ID
};

MKShadowV2F MKVertShadow(MKAppdata v)
{
    MKShadowV2F o;
    UNITY_SETUP_INSTANCE_ID(v);
    UNITY_TRANSFER_INSTANCE_ID(v, o);
    v.vertex.xyz = MKApplyVertexAnimation(v.vertex.xyz, v.normal);
    o.uv = TRANSFORM_TEX(v.uv, _AlbedoMap);
    TRANSFER_SHADOW_CASTER_NORMALOFFSET(o);
    return o;
}

float4 MKFragShadow(MKShadowV2F i) : SV_Target
{
    UNITY_SETUP_INSTANCE_ID(i);
    #ifdef _MK_ALPHA_CLIPPING
        half a = tex2D(_AlbedoMap, i.uv).a * _AlbedoColor.a;
        clip(a - _AlphaCutoff);
    #endif
    SHADOW_CASTER_FRAGMENT(i);
}

#endif
