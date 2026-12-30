// The picture on the television of the menu's skits, as an old tube shows it: scan lines, an aperture grille, a rolling
// bar, tracking tears, ghosting, colour fringes, halation (from the picture's mip levels) and the glass in front.
// The skit's timeline animates _Power (0 is off) and _Noise (1 is only static).
Shader "MenuSkits/Television Screen" {
    Properties {
        _BaseMap ("Picture", 2D) = "black" {}
        _Power ("Power", Range(0, 1)) = 1
        _Noise ("Static", Range(0, 1)) = 0
        _Brightness ("Brightness", Range(0, 4)) = 1.5
        [Header(Tube)]
        _Lines ("Scan lines, count", Float) = 88
        _LineStrength ("Scan lines, strength", Range(0, 1)) = 0.8
        _Triads ("Colour stripes, count", Float) = 120
        _TriadStrength ("Colour stripes, strength", Range(0, 1)) = 0.35
        _Bulge ("Bulge over the mesh's own", Range(0, 0.3)) = 0
        [Header(Signal)]
        _Fringe ("Colour fringes", Range(0, 0.02)) = 0.0045
        _Ghost ("Ghost", Range(0, 0.5)) = 0.1
        _Bar ("Rolling bar", Range(0, 1)) = 0.45
        _Tear ("Tears", Range(0, 1)) = 0.8
        [Header(Channel logo. In the corner of the picture)]
        [NoScaleOffset] _Logo ("Logo", 2D) = "black" {}
        _LogoShown ("Shown, 0 is no logo", Range(0, 1)) = 0
        _LogoPlace ("Middle (x, y), width, height", Vector) = (0.845, 0.815, 0.17, 0.2267)
        _LogoBrightness ("Brightness", Range(0, 4)) = 1.3
        [Header(Ripple. The glass is soft in the runaway programme)]
        _RippleX ("Middle, across the picture", Range(0, 1)) = 0.5
        _RippleY ("Middle, up the picture", Range(0, 1)) = 0.5
        _RippleAge ("Seconds since the touch", Float) = 0
        _RippleForce ("Force, 0 is none", Range(0, 2)) = 0
        [Header(Contact. A body goes through the glass in the runaway programme)]
        [HDR] _ContactColor ("Glow around the body", Color) = (0.12, 1.0, 2.0, 1)
        [Header(Light)]
        _Glow ("Halation", Range(0, 2)) = 0.55
        _Glass ("Glass reflection", Range(0, 1)) = 0.35
    }
    SubShader {
        Tags { "RenderPipeline" = "UniversalPipeline" "RenderType" = "Opaque" "Queue" = "AlphaTest" }
        Pass {
            Tags { "LightMode" = "UniversalForward" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            TEXTURE2D(_BaseMap);
            SAMPLER(sampler_BaseMap);
            SAMPLER(sampler_trilinear_clamp);
            CBUFFER_START(UnityPerMaterial)
                float4 _BaseMap_ST;
                float _Power, _Noise, _Brightness;
                float _Lines, _LineStrength, _Triads, _TriadStrength, _Bulge;
                float _Fringe, _Ghost, _Bar, _Tear;
                float _Glow, _Glass;
                float _RippleX, _RippleY, _RippleAge, _RippleForce;
                float4 _ContactColor;
                float4 _LogoPlace;
                float _LogoShown, _LogoBrightness;
            CBUFFER_END
            TEXTURE2D(_Logo);
            float4 _Logo_TexelSize;
            // 1 while a camera films this screen for the picture the screen itself shows (MenuSkitSelfFilmingCamera).
            float _MenuSkitScreenFilmed;
            // The slice of the body that goes through the glass and how bright its edge glows (MenuSkitGlassContact).
            TEXTURE2D(_MenuSkitContact);
            float _MenuSkitContactGlow;

            struct Attributes { float4 position : POSITION; float2 uv : TEXCOORD0; };
            struct Varyings { float4 position : SV_POSITION; float2 uv : TEXCOORD0; float3 view : TEXCOORD1; };

            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.uv = input.uv;
                float3 eye = TransformWorldToObject(_WorldSpaceCameraPos);
                output.view = eye - input.position.xyz;
                return output;
            }

            float Hash(float2 p) {
                float3 q = frac(float3(p.xyx) * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            float SmoothNoise(float x, float seed) {
                float i = floor(x);
                return lerp(Hash(float2(i, seed)), Hash(float2(i + 1, seed)), smoothstep(0, 1, frac(x)));
            }

            // The channel's logo is part of the signal: it tears, blurs and gets the lines together with the picture.
            half3 WithLogo(half3 picture, float2 uv, float lod) {
                float2 place = (uv - _LogoPlace.xy) / _LogoPlace.zw + 0.5;
                float2 within = step(abs(place - 0.5), 0.5);
                float finer = log2(_Logo_TexelSize.z / (_LogoPlace.z * 1024));
                half4 logo = SAMPLE_TEXTURE2D_LOD(_Logo, sampler_trilinear_clamp, place, max(0, lod + finer));
                return lerp(picture, logo.rgb * _LogoBrightness, logo.a * within.x * within.y * _LogoShown);
            }

            half3 Picture(float2 uv, float lod) {
                float2 edge = smoothstep(0, 0.004, uv) * smoothstep(0, 0.004, 1 - uv);
                half3 picture = min(SAMPLE_TEXTURE2D_LOD(_BaseMap, sampler_trilinear_clamp, uv, lod).rgb, 6);
                [branch] if (_LogoShown > 0.001)
                    picture = WithLogo(picture, uv, lod);
                return picture * edge.x * edge.y;
            }

            // How far a line of the picture slips sideways: a little always, a band of it in short bursts, all of it in static.
            float Slip(float y, float time) {
                float row = floor(y * _Lines);
                float frame = floor(time * 24);
                float slip = (Hash(float2(row, frame)) - 0.5) * 0.0025;
                float burst = step(0.86, Hash(float2(floor(time * 1.3), 7))) * step(frac(time * 1.3), 0.35);
                float band = frac(time * 0.9) * 1.4 - 0.2;
                float inBand = smoothstep(0.09, 0, abs(y - band));
                slip += burst * inBand * _Tear * (0.05 * (SmoothNoise(y * 40, frame) - 0.5) + 0.03);
                slip += (Hash(float2(row, frame + 3)) - 0.5) * 0.14 * _Noise;
                return slip;
            }

            float Contact(float2 uv, float lod) {
                float2 cut = SAMPLE_TEXTURE2D_LOD(_MenuSkitContact, sampler_trilinear_clamp, uv, lod).rg;
                return saturate(min(cut.r, cut.g));
            }

            // The slice, softened over a circle of this radius (in heights of the picture).
            float SoftContact(float2 uv, float radius) {
                float sum = 0;
                // Blurred picture between the places it is read at, or they would show as copies of the shape.
                float lod = max(0, log2(radius * 55));
                for (int i = 0; i < 16; i++) {
                    float turn = i * 2.39996;
                    sum += Contact(uv + float2(cos(turn) * 0.75, sin(turn)) * radius * sqrt((i + 0.5) / 16), lod);
                }
                return sum / 16;
            }

            // A hot line along the edge of the body and a halo of its shape around it, restless as a current.
            float ContactGlow(float2 uv, float time) {
                float around = atan2(uv.y - 0.3, (uv.x - 0.5) * 1.333);
                float restless = 0.75 + 0.5 * SmoothNoise(around * 5 + time * 6, 11) * SmoothNoise(around * 9 - time * 9, 12) * 2;
                float edge = SoftContact(uv, 0.03);
                return (edge * 2.0 + SoftContact(uv, 0.1) * 1.1 * restless + SoftContact(uv, 0.24) * 0.7) * _MenuSkitContactGlow;
            }

            half4 Frag(Varyings input) : SV_Target {
                float2 middle = input.uv - 0.5;
                float time = _Time.y;
                float2 bulged = middle * (1 + _Bulge * (dot(middle, middle) * 2 - 0.25));

                // Switched on, the picture is a bright line in the middle first, and then it opens.
                float open = smoothstep(0.25, 0.9, _Power);
                float width = smoothstep(0.0, 0.25, _Power);
                float2 uv = float2(bulged.x / max(width, 0.02), bulged.y / max(open, 0.012)) + 0.5;
                float inside = step(abs(uv.y - 0.5), 0.5) * step(abs(uv.x - 0.5), 0.5) * step(0.001, _Power);

                // Rings run from the touched place, as on water: they bend the picture and catch the light.
                float2 fromTouch = (uv - float2(_RippleX, _RippleY)) * float2(1.333, 1);
                float touchDistance = length(fromTouch);
                float behindFront = _RippleAge * 0.75 - touchDistance;
                float ring = sin(behindFront * 48) * exp(-abs(behindFront - 0.06) * 8) * smoothstep(-0.03, 0.02, behindFront);
                ring *= _RippleForce * exp(-_RippleAge * 1.7);
                uv += fromTouch / max(touchDistance, 0.02) * ring * 0.02;

                float2 slipped = uv + float2(Slip(uv.y, time), 0);
                float fringe = _Fringe * (0.4 + 3 * dot(middle, middle));
                half3 colour;
                colour.r = Picture(slipped + float2(fringe, 0), 0).r;
                colour.g = Picture(slipped, 0).g;
                colour.b = Picture(slipped - float2(fringe, 0), 0).b;
                colour += Picture(slipped - float2(0.022, 0), 1.5) * _Ghost;
                colour /= 1 + _Ghost;

                half3 halo = Picture(slipped, 3) * 0.45 + Picture(slipped, 4.2) * 0.35 + Picture(slipped, 5.4) * 0.3;
                colour += halo * halo * _Glow * (1 - _MenuSkitScreenFilmed);

                float frame = floor(time * 30);
                float grain = Hash(floor(uv * float2(190, _Lines)) + frame * 17);
                half3 snow = half3(0.78, 0.88, 1.0) * grain * (0.7 + 0.5 * SmoothNoise(uv.y * 7 + time * 9, 5));
                colour = lerp(colour, snow, saturate(_Noise));
                colour *= 1 + (grain - 0.5) * 0.12;

                float bar = frac(uv.y + time * 0.11);
                colour *= 1 + _Bar * (smoothstep(0.75, 0.97, bar) * smoothstep(1, 0.97, bar) - 0.25);
                colour *= 0.97 + 0.03 * sin(time * 71);

                // The finest patterns fade out where a pixel no longer holds them, or they would shimmer.
                float lineFade = saturate(1.4 - fwidth(uv.y) * _Lines * 2);
                float bright = saturate(dot(colour, half3(0.3, 0.5, 0.2)));
                float scan = 0.5 + 0.5 * cos(uv.y * _Lines * TWO_PI);
                colour *= 1 + _LineStrength * lineFade * (scan * 1.3 - 0.75) * (1 - 0.45 * bright);
                float stripeFade = saturate(1.6 - fwidth(uv.x) * _Triads * 3);
                half3 stripes = 0.5 + 0.5 * cos(TWO_PI * (uv.x * _Triads - half3(0, 0.3333, 0.6667)));
                colour *= 1 + _TriadStrength * stripeFade * (stripes * 1.6 - 0.75);

                colour *= 1 - smoothstep(0.1, 0.62, dot(middle, middle)) * 1.2;
                colour += max(ring, 0) * half3(0.35, 0.5, 0.6) * 0.7;
                colour *= _Brightness;
                // Shown again and again inside itself, the picture must fade and not build up.
                colour = lerp(colour, min(colour * 0.9 / _Brightness, 0.8), _MenuSkitScreenFilmed);
                [branch] if (_MenuSkitContactGlow > 0.001)
                    colour += _ContactColor.rgb * ContactGlow(uv, time);
                float flash = saturate(1 - abs(_Power - 0.25) * 4) * step(0.001, _Power);
                colour += flash * half3(0.8, 0.9, 1.0) * 2.5;

                half3 off = half3(0.012, 0.014, 0.022);
                half3 result = off + colour * inside;

                // The glass: a soft window reflected near the top left corner.
                float3 view = normalize(input.view);
                float3 normal = normalize(float3(-middle.x * 0.9, middle.y * 0.7, 1));
                float3 reflected = reflect(-view, normal);
                float2 window = (reflected.xy - float2(0.30, 0.42)) / float2(0.16, 0.12);
                float2 pane = smoothstep(1.25, 0.8, abs(window)) * (0.35 + 0.65 * smoothstep(0.04, 0.12, abs(window)));
                float fresnel = pow(1 - saturate(dot(normal, view)), 3);
                result += half3(0.55, 0.75, 1.0) * _Glass * (pane.x * pane.y * 0.28 + fresnel * 0.5);
                return half4(result, 1);
            }
            ENDHLSL
        }
        Pass {
            Tags { "LightMode" = "DepthNormals" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Attributes { float4 position : POSITION; float3 normal : NORMAL; };
            struct Varyings { float4 position : SV_POSITION; float3 normal : TEXCOORD0; };
            Varyings Vert(Attributes input) {
                Varyings output;
                output.position = TransformObjectToHClip(input.position.xyz);
                output.normal = TransformObjectToWorldNormal(input.normal);
                return output;
            }
            half4 Frag(Varyings input) : SV_Target { return half4(NormalizeNormalPerPixel(input.normal), 0); }
            ENDHLSL
        }
    }
}
