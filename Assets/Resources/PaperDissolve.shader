Shader "UI/PaperDissolve"
{
 Properties {
  [PerRendererData] _MainTex ("Paper", 2D) = "white" {}
  _Progress ("Dissolve", Range(0,1)) = 0
 }
 SubShader {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Cull Off ZWrite Off ZTest [unity_GUIZTestMode]
  Blend SrcAlpha OneMinusSrcAlpha
  Pass {
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   sampler2D _MainTex;
   float _Progress;
   struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; fixed4 col:COLOR; };
   V vert(appdata_full v) {
    V o; o.pos=UnityObjectToClipPos(v.vertex); o.uv=v.texcoord.xy; o.col=v.color; return o;
   }
   float grain(float2 p) { return frac(sin(dot(floor(p),float2(17.1,73.9)))*4321.23); }
   fixed4 frag(V i):SV_Target {
    fixed4 c=tex2D(_MainTex,i.uv)*i.col;
    float edge=.55*i.uv.y+.14*i.uv.x+.09*grain(i.uv*12)+.22*grain(i.uv*56);
    float d=edge-lerp(-.12,1.12,_Progress);
    c.rgb+=float3(.24,.16,.065)*(1-smoothstep(.0,.11,abs(d)));
    c.a*=smoothstep(-.07,.07,d);
    return c;
   }
   ENDCG
  }
 }
}
