Shader "Custom/ColorCycle" {
	Properties {
		_MainTex ("Base (RGB)", 2D) = "white" {}
		colorMap ("Base (RGB)", 2D) = "white" {}
		_CycleSpeed ("Cycle Speed", Float) = 2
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
	Fallback "Diffuse"
}