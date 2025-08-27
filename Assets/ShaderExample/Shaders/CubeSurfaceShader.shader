Shader "MyShader/CubeShader"{ // 这里指定shader的名字，不要求与文件名保持一致

    Properties{
        // 属性
        _Color("_Color", Color) = (1, 0, 0, 1)
    }

    // SubShader可以有很多个，写多个其实就是为了适配不同型号的显卡，第一个可以实现就使用第一个
    SubShader{
        // 至少有一个Pass块
        Pass{
            // 在这里使用CG语言编写Shader代码，也可以用其他语言如：HLSLPROGRAM等
            CGPROGRAM

            ENDCG
        }
    }

    // 后备方案的Shader
    Fallback "VertexLit"
}