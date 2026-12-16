Shader "Course/CustomLighting" {
 Properties { _Color("Color",Color)=(1,1,1,1) _MainTex("Albedo",2D)="white"{} _BumpMap("Normal",2D)="bump"{} _Shininess("Shininess",Range(8,128))=32 }
 SubShader { Tags {"RenderType"="Opaque"} Pass { Tags {"LightMode"="ForwardBase"}
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "UnityCG.cginc"
 #include "Lighting.cginc"
 sampler2D _MainTex,_BumpMap; float4 _MainTex_ST,_Color; float _Shininess;
 struct A {float4 vertex:POSITION;float3 normal:NORMAL;float4 tangent:TANGENT;float2 uv:TEXCOORD0;};
 struct V {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float3 t:TEXCOORD2;float3 b:TEXCOORD3;float2 uv:TEXCOORD4;};
 V vert(A a){V o;o.pos=UnityObjectToClipPos(a.vertex);o.world=mul(unity_ObjectToWorld,a.vertex).xyz;o.n=UnityObjectToWorldNormal(a.normal);o.t=UnityObjectToWorldDir(a.tangent.xyz);o.b=cross(o.n,o.t)*a.tangent.w*unity_WorldTransformParams.w;o.uv=TRANSFORM_TEX(a.uv,_MainTex);return o;}
 fixed4 frag(V i):SV_Target {float3 m=UnpackNormal(tex2D(_BumpMap,i.uv));float3 n=normalize(m.x*i.t+m.y*i.b+m.z*i.n);float3 l=normalize(UnityWorldSpaceLightDir(i.world));float3 v=normalize(_WorldSpaceCameraPos-i.world);float3 h=normalize(l+v);float d=max(0,dot(n,l));float s=d>0?pow(max(0,dot(n,h)),_Shininess):0;float3 baseColor=tex2D(_MainTex,i.uv).rgb*_Color.rgb;return float4(baseColor*(.18+d*_LightColor0.rgb)+s*.3*_LightColor0.rgb,1);}
 ENDCG
 } } Fallback "Diffuse"
}
