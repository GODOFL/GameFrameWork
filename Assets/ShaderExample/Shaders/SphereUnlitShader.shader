Shader "Unlit/SphereUnlitShader"
{
    Properties { // input data
        // 属性的名称("属性的显示名称", 属性的类型)
        _ColorA("ColorA", Color) = (0, 0, 0, 1)
        _ColorB("ColorB", Color) = (1, 1, 1, 1)

        // _Scale("UV Scale", Float) = 1
        // _Offset("UV Offset", Float) = 0

        _ColorStart("Color Start", Range(0, 1)) = 0
        _ColorEnd("Color End", Range(0, 1)) = 1
    }
    SubShader {
        Tags { "RenderType"="Opaque" }

        Pass {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

            float4 _ColorA;
            float4 _ColorB;

            // float _Scale;
            // float _Offset;

            float _ColorStart;
            float _ColorEnd;

            // automatically filled out by Unity
            struct MeshData {              // per-vertex mesh data
                float4 vertex : POSITION;  // vertex position    冒号前面是变量名称，表示传递给顶点着色器的每个顶点的位置数据；冒号后面是语义标记，表示该变量包含顶点的位置信息
                float3 normals : NORMAL;   // 法线信息
                // float4 tangent : TANGENT;  // 切线信息
                float2 uv0 : TEXCOORD0;
                // float2 uv : TEXCOORD0;     // uv coordinates
            };

            struct Interpolators {
                float4 vertex : SV_POSITION;   // clip space position
                float3 normal : TEXCOORD0;
                float2 uv : TEXCOORD1;
            };

            Interpolators vert (MeshData v) {
                Interpolators o;
                o.vertex = UnityObjectToClipPos(v.vertex);  // 对象空间转换到裁剪空间
                o.normal = UnityObjectToWorldNormal(v.normals);  // 物体空间转为世界空间，在物体空间法向会随物体旋转而改变，在世界空间中则不会
                o.uv = v.uv0;   //(v.uv + _Offset) * _Scale;
                return o;
            }

            float InverseLerp(float a, float b, float v){
                return (v - a) / (b - a);
            }

            // float (32 bit float)
            // half (16 bit float)
            // fixed (lower precision) -1 to 1   颜色信息
            // float4 -> half4 -> fixed4
            // float4*4 -> half4*4 (C#: Matrix4*4)

            float4 frag (Interpolators i) : SV_Target {

                // blender between two colors based on the X UV coordinate

                float t = InverseLerp(_ColorStart, _ColorEnd, i.uv.x);

                float4 outColor = lerp(_ColorA, _ColorB, t);

                return outColor;
            }
            ENDCG
        }
    }
}
