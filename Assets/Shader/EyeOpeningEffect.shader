// Unity URP Unlit Shader for a Screen-Space Eye Opening Effect
Shader "Tutorial/EyeOpeningUnlit"
{
     // 定义Shader在Inspector中可调节的参数
    Properties
    {
        _Radius ("Radius", Range(0, 1.0)) = 0.0
        _Stretch ("Stretch (X:Width, Y:Height)", Vector) = (1.0, 0.5, 0, 0) // 默认是一个宽>高的椭圆
    }

    SubShader
    {
        // 渲染标签，对于URP和透明效果至关重要
        Tags { "RenderType"="Transparent" "Queue"="Transparent+1" "RenderPipeline"="UniversalPipeline" }

        Pass
        {
            // 关闭剔除和深度写入，设置混合模式为经典的Alpha Blend
            Blend SrcAlpha OneMinusSrcAlpha
            Cull Off
            ZWrite Off

            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            // 包含URP的核心库文件
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            // 定义材质属性块
            CBUFFER_START(UnityPerMaterial)
                float _Radius;
                float2 _Stretch; // 使用float2接收Vector的前两个值
            CBUFFER_END

            // 顶点着色器的输入结构
            struct Attributes
            {
                float4 positionOS   : POSITION;
                float2 uv           : TEXCOORD0;
            };

            // 顶点着色器到片元着色器的输出结构 (Varyings)
            struct Varyings
            {
                float4 positionCS   : SV_POSITION;
                float2 uv           : TEXCOORD0;
            };

            // 顶点着色器
            Varyings vert(Attributes IN)
            {
                Varyings OUT;
                OUT.positionCS = TransformObjectToHClip(IN.positionOS.xyz);
                OUT.uv = IN.uv;
                return OUT;
            }

            // 片元着色器
            half4 frag(Varyings IN) : SV_Target
            {
                // 将UV坐标[0,1]范围重映射到[-0.5, 0.5]，使(0,0)成为屏幕中心
                float2 centeredUV = IN.uv - 0.5;

                float2 stretchedUV = centeredUV / max(_Stretch, 1e-6);

                // 计算到中心的“拉伸后”距离
                float dist = length(stretchedUV);

                // step(edge, x)函数: 如果x < edge，返回0；否则返回1。
                float alpha = step(_Radius, dist);

                // 输出最终颜色
                return half4(0, 0, 0, alpha);
            }
            ENDHLSL
        }
    }
}