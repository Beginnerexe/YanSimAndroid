Shader "TearsAnimated" {
	Properties {
		_MainTex ("Base (RGBA)", 2D) = "white" {}
		_NoiseTex ("Noise (RGB)", 2D) = "black" {}
		_TearReveal ("TearReveal", Range(0, 1)) = 0.35
		_TearOpacity ("TearOpacity", Float) = 1
		_AnimSpeed ("AnimSpeed", Float) = 1
		_AnimFreq ("AnimFreq", Float) = 1
		_AnimPower ("AnimPower", Float) = 1
		_ShrinkSize ("ShrinkSize", Range(0, 0.003)) = 0
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200
		CGPROGRAM
#pragma surface surf Lambert noforwardadd
#pragma target 2.0

		sampler2D _MainTex;
		struct Input
		{
			float2 uv_MainTex;
		};

		void surf(Input IN, inout SurfaceOutput o)
		{
			fixed4 c = tex2D(_MainTex, IN.uv_MainTex);
			o.Albedo = c.rgb;
			o.Alpha = c.a;
		}
		ENDCG
	}
	Fallback "Toon/Basic"
}