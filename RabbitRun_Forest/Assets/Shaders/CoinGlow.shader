Shader "Course/CoinGlow" { Properties { _Color("Gold",Color)=(1,.65,.06,1) _Glow("Glow",Range(0,3))=1.1 } SubShader { Tags {"RenderType"="Opaque"} Pass { CGPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "UnityCG.cginc"
float4 _Color;float _Glow;
struct A{float4 vertex:POSITION;float3 normal:NORMAL;};struct V{float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 w:TEXCOORD1;};
V vert(A a){V o;o.pos=UnityObjectToClipPos(a.vertex);o.n=UnityObjectToWorldNormal(a.normal);o.w=mul(unity_ObjectToWorld,a.vertex).xyz;return o;}
fixed4 frag(V i):SV_Target{float rim=pow(1-saturate(dot(normalize(i.n),normalize(_WorldSpaceCameraPos-i.w))),2);return float4(_Color.rgb*(.6+_Glow*rim+.15*sin(_Time.y*3)),1);}
ENDCG
} } Fallback "Diffuse" }
