using System;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public static class BuildCourseScene
{
    const string Root="Assets/Generated";
    const string ScenePath=Root+"/Platformer.unity";
    [MenuItem("Course Project/Generate Nature Adventure")]
    public static void Generate()
    {
        if(EditorApplication.isPlaying) return;
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if(AssetDatabase.IsValidFolder(Root)) { if(!EditorUtility.DisplayDialog("Regenerate?","Generated scene and assets will be replaced.","Regenerate","Cancel")) return; AssetDatabase.DeleteAsset(Root); }
        AssetDatabase.CreateFolder("Assets","Generated");
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        PlayerSettings.colorSpace=ColorSpace.Linear;
        PlayerSettings.companyName="Computer Graphics"; PlayerSettings.productName="Rabbit Run - Forest Platformer";
        EditorSettings.serializationMode=SerializationMode.ForceText;
        QualitySettings.antiAliasing=0; // HDR camera uses SMAA instead of MSAA.
        QualitySettings.shadowDistance=90; QualitySettings.shadowCascades=4;
        QualitySettings.anisotropicFiltering=AnisotropicFiltering.ForceEnable;
        QualitySettings.globalTextureMipmapLimit=0;
        PlayerSettings.defaultScreenWidth=1920; PlayerSettings.defaultScreenHeight=1080;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.defaultWebScreenWidth=1280; PlayerSettings.defaultWebScreenHeight=720;
        var settings=AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
        if(settings.Length>0){var so=new SerializedObject(settings[0]);var p=so.FindProperty("activeInputHandler");if(p!=null){p.intValue=2;so.ApplyModifiedPropertiesWithoutUndo();}}
        var checker=Texture("Stone tiles",false); var normal=Texture("Normal",true); var metal=Solid("Metallic",new Color(.08f,.08f,.08f,.45f));
        var grassTex=NatureTexture("Meadow grass",0); var dirtTex=NatureTexture("Earth",1); var woodTex=NatureTexture("Wood grain",2); var ground=Mat("Ground",Color.white,grassTex,normal,null); ground.mainTextureScale=new Vector2(2,2);
        var stone=Mat("Stone",new Color(.58f,.68f,.76f),checker,normal,metal); stone.mainTextureScale=new Vector2(2,2);
        var waterMat=Mat("Water",new Color(.18f,.32f,.25f),checker,null,null); waterMat.mainTexture=WaveTexture();waterMat.mainTextureScale=new Vector2(5,12); waterMat.SetFloat("_Glossiness",.88f);
        var blue=Mat("Rabbit fur",new Color(.64f,.43f,.26f),null,null,null);
        var white=Mat("PlayerWhite",new Color(.93f,.86f,.73f),null,null,null);
        var wood=Mat("Door",Color.white,woodTex,normal,null);
        var gold=new Material(Shader.Find("Course/CoinGlow")); Save(gold,"Gold.mat");
        var custom=new Material(Shader.Find("Course/CustomLighting")); custom.SetColor("_Color",new Color(.7f,.85f,1));custom.SetTexture("_MainTex",checker); custom.SetTexture("_BumpMap",normal);Save(custom,"CustomLighting.mat");
        var sky=new Material(Shader.Find("Skybox/Procedural"));sky.SetColor("_SkyTint",new Color(.45f,.68f,.9f));sky.SetColor("_GroundColor",new Color(.29f,.44f,.53f));sky.SetFloat("_AtmosphereThickness",.85f);Save(sky,"Sky.mat");RenderSettings.skybox=sky;RenderSettings.ambientMode=AmbientMode.Trilight;RenderSettings.ambientSkyColor=new Color(.7f,.8f,1);RenderSettings.ambientEquatorColor=new Color(.45f,.5f,.55f);RenderSettings.ambientGroundColor=new Color(.3f,.35f,.4f);
        var sun=LightObject("Sun",LightType.Directional,new Vector3(0,8,0),1.15f,new Color(1,.94f,.84f));sun.transform.rotation=Quaternion.Euler(48,-35,0);RenderSettings.sun=sun;RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogColor=new Color(.68f,.75f,.67f);RenderSettings.fogDensity=.019f;QualitySettings.pixelLightCount=4;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;
        LightObject("Point lamp",LightType.Point,new Vector3(0,3,8),1.7f,new Color(.55f,.75f,1));
        var spot=LightObject("Finish spotlight",LightType.Spot,new Vector3(0,5,76),2,new Color(1,.86f,.52f));spot.transform.rotation=Quaternion.Euler(65,0,0);spot.spotAngle=65;
        var probe=new GameObject("Reflection probe").AddComponent<ReflectionProbe>();probe.transform.position=new Vector3(0,3,38);probe.size=new Vector3(32,16,90);probe.mode=ReflectionProbeMode.Baked;probe.resolution=64;
        var lp=new GameObject("Light probes").AddComponent<LightProbeGroup>();var points=new System.Collections.Generic.List<Vector3>();for(int z=0;z<=84;z+=7)for(int x=-3;x<=3;x+=6)for(int y=1;y<=4;y+=3)points.Add(new Vector3(x,y,z));lp.probePositions=points.ToArray();
        var game=new GameObject("Game controller").AddComponent<PlatformGame>();game.sun=sun;
        var floor=new GameObject("Procedural starting trail");floor.transform.position=new Vector3(0,-.20f,0);var mesh=GroundMesh();floor.AddComponent<MeshFilter>().sharedMesh=mesh;floor.AddComponent<MeshRenderer>().sharedMaterial=Mat("Trail start",Color.white,dirtTex,null,null);floor.AddComponent<MeshCollider>().sharedMesh=mesh;Static(floor);
        var pool=Cube("Animated water",new Vector3(0,-1.3f,16.3f),new Vector3(108,.2f,4.1f),waterMat); var secondStream=Cube("Second stream",new Vector3(0,-1.3f,55.2f),new Vector3(108,.2f,4.1f),waterMat); Object.DestroyImmediate(secondStream.GetComponent<Collider>());Object.DestroyImmediate(pool.GetComponent<Collider>());game.water=pool.transform;game.waterMaterial=waterMat;
        // A continuous route with reachable gaps and three visual zones.
        var sand=Mat("Sand",Color.white,dirtTex,normal,null);
        var violet=Mat("Violet",new Color(.75f,.77f,.69f),checker,normal,null);
        var dark=Mat("Dark rock",new Color(.26f,.32f,.40f),null,null,null);
        var hazard=Mat("Hazard orange",new Color(1,.24f,.08f),null,null,null);
        var route=new Vector3[]{new Vector3(0,0,0),new Vector3(0,0,6.5f),new Vector3(2,0,13),new Vector3(4,0,19.5f),new Vector3(2,.5f,26),new Vector3(-1,1,32.5f),new Vector3(-3,1,39),new Vector3(-1,1,45.5f),new Vector3(2,.5f,52),new Vector3(4,0,58.5f),new Vector3(2,0,65),new Vector3(0,0,71.5f),new Vector3(0,0,78)};
        for(int i=0;i<route.Length;i++){
            Vector3 q=route[i]; Material top=i<5?ground:i<9?sand:violet;
            
            
            for(int side=-1;side<=1;side+=2){
                
            }
            if(i==4||i==8){var pad=Cube("Checkpoint "+i,q+new Vector3(0,.06f,0),new Vector3(4,.12f,1.2f),custom);GameObjectUtility.SetStaticEditorFlags(pad,0);pad.GetComponent<BoxCollider>().isTrigger=true;pad.GetComponent<BoxCollider>().size=new Vector3(1,5,1);var cp=pad.AddComponent<Checkpoint>();cp.spawn=q+Vector3.up*.85f;cp.game=game;}
            if(i==2||i==6||i==10){Cube("Jump hurdle",q+new Vector3(0,.3f,.8f),new Vector3(2.4f,.6f,.35f),dark);}
            if(i==3||i==7||i==9){var bar=Cube("Rotating obstacle",q+new Vector3(0,.55f,.1f),new Vector3(3.6f,.22f,.26f),hazard);GameObjectUtility.SetStaticEditorFlags(bar,0);bar.GetComponent<BoxCollider>().isTrigger=true;var h=bar.AddComponent<SpinHazard>();h.game=game;h.speed=i==7?-75:60;}
        }
        CreateNaturalTerrain(route,grassTex,dirtTex,normal,wood,dark);
        var bridgeModel=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/ForestBridge.obj");
        if(bridgeModel){var bridge=(GameObject)PrefabUtility.InstantiatePrefab(bridgeModel);bridge.name="Custom forest bridge (OBJ)";bridge.transform.position=new Vector3(0,.03f,3.25f);foreach(var r in bridge.GetComponentsInChildren<Renderer>())r.sharedMaterial=wood;}

        for(int i=0;i<4;i++){int j=1+i*3;Vector3 mid=(route[j]+route[j+1])*.5f;Moving("Bezier bridge "+(i+1),mid+new Vector3(-1.4f,-.15f,0),mid+new Vector3(1.4f,-.15f,0),wood);}
        LightObject("Middle lamp",LightType.Point,new Vector3(-2,4,39),2,new Color(1,.72f,.4f));
        LightObject("Final lamp",LightType.Point,new Vector3(2,4,65),2,new Color(.7f,.55f,1));
        game.totalCoins=route.Length-1;
        var player=new GameObject("Player");player.layer=8;player.transform.position=new Vector3(0,.85f,-1.5f);var body=player.AddComponent<Rigidbody>();body.constraints=RigidbodyConstraints.FreezeRotation;body.interpolation=RigidbodyInterpolation.Interpolate;body.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;var cap=player.AddComponent<CapsuleCollider>();cap.height=1.5f;cap.radius=.35f;game.player=body;
        var rig=new GameObject("Character rig");rig.transform.SetParent(player.transform,false);game.visual=rig.transform;game.character=MakeRig(rig,blue,white);
        var camera=new GameObject("Main Camera").AddComponent<Camera>();camera.tag="MainCamera";camera.transform.position=player.transform.position+new Vector3(0,2.8f,-5.7f);camera.transform.rotation=Quaternion.Euler(20,0,0);camera.orthographicSize=7;camera.fieldOfView=60;camera.useOcclusionCulling=true;camera.allowHDR=true;camera.allowMSAA=false;camera.allowDynamicResolution=false;camera.gameObject.AddComponent<AudioListener>();game.view=camera;
        SetupPost(camera);
        var carrotMat=Mat("Carrot orange",new Color(1,.32f,.045f),null,null,null); var leafMat=Mat("Carrot leaves",new Color(.17f,.48f,.08f),null,null,null);
        for(int i=0;i<game.totalCoins;i++){
            var coin=new GameObject("Carrot "+(i+1));coin.transform.position=route[i]+new Vector3(i%2==0?-1.3f:1.3f,.8f,-.9f);
            Carrot(coin.transform,carrotMat,leafMat,gold);
            var trigger=coin.AddComponent<SphereCollider>();trigger.radius=.6f;trigger.isTrigger=true;coin.AddComponent<CoinPickup>().game=game;
        }
        Cube("Left gate pillar",new Vector3(-1.5f,1,79.2f),new Vector3(.5f,2,.6f),custom);Cube("Right gate pillar",new Vector3(1.5f,1,79.2f),new Vector3(.5f,2,.6f),custom);
        var gate=Cube("Exit door",new Vector3(0,1,79.2f),new Vector3(2.5f,2,.35f),wood);GameObjectUtility.SetStaticEditorFlags(gate,0);game.door=MakeDoor(gate);
        var finish=Cube("Finish trigger",new Vector3(0,.8f,80f),new Vector3(6,3,1.5f),white);Object.DestroyImmediate(finish.GetComponent<MeshRenderer>());finish.GetComponent<BoxCollider>().isTrigger=true;finish.AddComponent<FinishZone>().game=game;
        game.audioSource=game.gameObject.AddComponent<AudioSource>();game.pickup=Tone("Pickup",800,.16f);game.jump=Tone("Jump",330,.12f);
        var ps=new GameObject("Carrot particles").AddComponent<ParticleSystem>();var main=ps.main;main.loop=false;main.playOnAwake=false;main.startLifetime=.65f;main.startSpeed=2.5f;main.startSize=.13f;main.startColor=new Color(1,.7f,.12f);main.simulationSpace=ParticleSystemSimulationSpace.World;var emission=ps.emission;emission.enabled=false;var shape=ps.shape;shape.shapeType=ParticleSystemShapeType.Sphere;shape.radius=.15f;var particleMat=new Material(Shader.Find("Particles/Standard Unlit"));Save(particleMat,"Particles.mat");ps.GetComponent<ParticleSystemRenderer>().sharedMaterial=particleMat;game.sparks=ps;
        EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene,ScenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};AssetDatabase.SaveAssets();Selection.activeGameObject=game.gameObject;
        Debug.Log("Scene generated. Play-test; bake light probes and occlusion, then test Web build.");
    }
    static void Save(Object o,string name){AssetDatabase.CreateAsset(o,Root+"/"+name);}
    static Material Mat(string name,Color c,Texture2D a,Texture2D n,Texture2D m){var x=new Material(Shader.Find("Standard"));x.color=c;if(a)x.mainTexture=a;if(n){x.SetTexture("_BumpMap",n);x.EnableKeyword("_NORMALMAP");}if(m){x.SetTexture("_MetallicGlossMap",m);x.EnableKeyword("_METALLICGLOSSMAP");}Save(x,name+".mat");return x;}
    static Texture2D Solid(string name,Color color){var t=new Texture2D(4,4,TextureFormat.RGBA32,true,true);var p=new Color[16];for(int i=0;i<p.Length;i++)p[i]=color;t.SetPixels(p);t.Apply();Save(t,name+".asset");return t;}
    static Texture2D Texture(string name,bool normal){int n=1024;var t=new Texture2D(n,n,TextureFormat.RGBA32,true,normal);for(int y=0;y<n;y++)for(int x=0;x<n;x++){float u=x/(n/4f),v=y/(n/4f);float edge=Mathf.Min(Mathf.Min(u%1,1-u%1),Mathf.Min(v%1,1-v%1));float noise=(.7f*Mathf.PerlinNoise(x*.01125f,y*.01125f)+.3f*Mathf.PerlinNoise(x*.09f,y*.09f));float q=edge<.035f?.46f:Mathf.Lerp(.79f,.99f,noise);var c=normal?new Color(1,.5f+.045f*Mathf.Sin(y*.05f),1,.5f+.045f*Mathf.Cos(x*.05f)):new Color(q,q,q,1);t.SetPixel(x,y,c);}t.filterMode=FilterMode.Trilinear;t.anisoLevel=8;t.wrapMode=TextureWrapMode.Repeat;t.Apply();Save(t,name+".asset");return t;}
    static Texture2D WaveTexture(){int n=1024;var t=new Texture2D(n,n,TextureFormat.RGBA32,true);for(int y=0;y<n;y++)for(int x=0;x<n;x++){float u=x*2*Mathf.PI/n,v=y*2*Mathf.PI/n;float wave=.5f+.5f*Mathf.Sin(5*u+2*Mathf.Sin(3*v));float ripple=.5f+.5f*Mathf.Cos(6*v+2*Mathf.Sin(2*u));float q=.68f+.26f*wave*ripple;t.SetPixel(x,y,new Color(q,q,Mathf.Min(1,q+.12f)));}t.wrapMode=TextureWrapMode.Repeat;t.filterMode=FilterMode.Trilinear;t.anisoLevel=8;t.Apply();Save(t,"Water ripples.asset");return t;}
    static GameObject Ornament(PrimitiveType type,string name,Vector3 pos,Vector3 size,Material material,Transform parent){var o=GameObject.CreatePrimitive(type);o.name=name;o.transform.position=pos;o.transform.localScale=size;o.transform.SetParent(parent,true);o.GetComponent<Renderer>().sharedMaterial=material;Object.DestroyImmediate(o.GetComponent<Collider>());Static(o);return o;}
    static Texture2D NatureTexture(string name,int type){
        int n=1024; var tex=new Texture2D(n,n,TextureFormat.RGBA32,true); var pixels=new Color[n*n];
        for(int y=0;y<n;y++)for(int x=0;x<n;x++){
            float a=Mathf.PerlinNoise(x*.018f,y*.018f), b=Mathf.PerlinNoise(x*.13f,y*.13f);
            float v=.6f*a+.4f*b;
            Color low=type==0?new Color(.12f,.24f,.06f):type==1?new Color(.26f,.16f,.08f):new Color(.25f,.12f,.045f);
            Color high=type==0?new Color(.46f,.61f,.22f):type==1?new Color(.63f,.47f,.29f):new Color(.73f,.48f,.22f);
            if(type==2)v=.5f+.45f*Mathf.Sin(x*.08f+4*Mathf.PerlinNoise(x*.006f,y*.002f));
            pixels[y*n+x]=Color.Lerp(low,high,v);
        }tex.SetPixels(pixels);tex.wrapMode=TextureWrapMode.Repeat;tex.filterMode=FilterMode.Trilinear;tex.anisoLevel=8;tex.Apply();Save(tex,name+".asset");return tex;
    }
    static void Decorate(Vector3[] route,Material rock,Material grass,Material sand,Material blue){
        var env=new GameObject("Forest environment - visual only").transform;
        var bark=Mat("Tree bark",Color.white,NatureTexture("Bark grain",2),null,null);
        var leaves=Mat("Forest leaves",new Color(.18f,.39f,.10f),null,null,null);
        var leaves2=Mat("Young foliage",new Color(.32f,.49f,.12f),null,null,null);
        var flower=Mat("Wildflower",new Color(.93f,.72f,.16f),null,null,null);
        var rng=new System.Random(42);
        for(int i=0;i<route.Length;i++){Vector3 q=route[i];
            Ornament(PrimitiveType.Sphere,"Weathered river bank",q+Vector3.down*1.25f,new Vector3(5.7f,2.2f,5.5f),rock,env);
            for(int side=-1;side<=1;side+=2){
                for(int k=0;k<5;k++){Vector3 pos=q+new Vector3(side*(2.25f+(float)rng.NextDouble()*.35f),.13f,-2f+k*.85f); Ornament(PrimitiveType.Sphere,"Grass tuft",pos,new Vector3(.22f,.32f,.22f),leaves2,env); if(k%2==0)Ornament(PrimitiveType.Sphere,"Wildflower",pos+Vector3.up*.18f,Vector3.one*.12f,flower,env);}
            }
        }
        // Continuous hills on both banks; no colliders, so the obstacle route stays intact.
        for(int side=-1;side<=1;side+=2)for(int i=0;i<11;i++){
            float z=-10+i*10; float x=side*(15+(float)rng.NextDouble()*3);
            Vector3 q=new Vector3(x,-3.0f,z); Ornament(PrimitiveType.Sphere,"Rolling meadow",q,new Vector3(23,6,17),grass,env);
            for(int j=0;j<4;j++){Vector3 t=new Vector3(x+side*(j%2)*3,-.4f,z-4+j*2.5f);Tree(t,2.7f+(float)rng.NextDouble()*2,bark,j%2==0?leaves:leaves2,env);}
        }
        for(int i=0;i<12;i++){float x=(i%2==0?-1:1)*(35+i%3*7); Ornament(PrimitiveType.Sphere,"Distant wooded hill",new Vector3(x,-4,i*9),new Vector3(35,12+i%4*3,28),grass,env);}
        Ornament(PrimitiveType.Cube,"Wooden gate lintel",new Vector3(0,2.25f,79.2f),new Vector3(3.6f,.45f,.8f),bark,env);
    }

    static float TrailCenter(Vector3[] route,float z){float t=Mathf.Clamp(z/6.5f,0,route.Length-1);int a=Mathf.Min((int)t,route.Length-2);return Mathf.Lerp(route[a].x,route[a+1].x,t-a);}
    static float TrailHeight(Vector3[] route,float z){float t=Mathf.Clamp(z/6.5f,0,route.Length-1);int a=Mathf.Min((int)t,route.Length-2);return Mathf.Lerp(route[a].y,route[a+1].y,t-a);}
    static float Stream(float z){return Mathf.Max(Mathf.Exp(-Mathf.Pow((z-16.3f)/1.35f,4)),Mathf.Exp(-Mathf.Pow((z-55.2f)/1.35f,4)));}
    static void CreateNaturalTerrain(Vector3[] route,Texture2D grassTex,Texture2D dirtTex,Texture2D normal,Material wood,Material rock){
        var data=new TerrainData();data.heightmapResolution=257;data.alphamapResolution=256;data.size=new Vector3(110,18,120);
        var grass=new TerrainLayer();grass.diffuseTexture=grassTex;grass.normalMapTexture=normal;grass.tileSize=new Vector2(3,3);Save(grass,"GrassLayer.terrainlayer");
        var soil=new TerrainLayer();soil.diffuseTexture=dirtTex;soil.tileSize=new Vector2(4,4);Save(soil,"SoilLayer.terrainlayer");data.terrainLayers=new[]{grass,soil};
        var heights=new float[257,257];for(int j=0;j<257;j++)for(int i=0;i<257;i++){
            float x=-55+i*110f/256,z=-15+j*120f/256;float d=Mathf.Abs(x-TrailCenter(route,z));float h=TrailHeight(route,z)+Mathf.SmoothStep(0,1,Mathf.InverseLerp(3,18,d))*(2+8*Mathf.PerlinNoise(x*.045f+20,z*.045f));
            h+=Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.8f,8,d))*(Mathf.PerlinNoise(x*.22f+20,z*.22f)-.5f)*1.2f;h=Mathf.Lerp(h,-2.2f,Stream(z));heights[j,i]=Mathf.Clamp01((h+4)/18);}
        data.SetHeights(0,0,heights);var alpha=new float[256,256,2];for(int j=0;j<256;j++)for(int i=0;i<256;i++){float x=-55+i*110f/255,z=-15+j*120f/255;float d=Mathf.Abs(x-TrailCenter(route,z));float dirt=1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.7f,3.2f,d));dirt=Mathf.Max(dirt,Stream(z)*.7f);alpha[j,i,0]=1-dirt;alpha[j,i,1]=dirt;}data.SetAlphamaps(0,0,alpha);Save(data,"ForestTerrain.asset");
        var terrain=Terrain.CreateTerrainGameObject(data);terrain.name="Forest valley - Unity Terrain";terrain.transform.position=new Vector3(-55,-4,-15);Static(terrain);
        var env=new GameObject("Forest vegetation").transform;var bark=Mat("Natural bark",new Color(.35f,.24f,.15f),null,null,null);var leaf=Mat("Pine canopy",new Color(.14f,.29f,.095f),null,null,null);var shrub=Mat("Shrub",new Color(.26f,.43f,.12f),null,null,null);var rng=new System.Random(72);
        for(int k=0;k<140;k++){float z=-10+(float)rng.NextDouble()*108;float side=k%2==0?1:-1;float x=TrailCenter(route,z)+side*(5+(float)rng.NextDouble()*39);if(Stream(z)>.25f)continue;float y=terrain.GetComponent<Terrain>().SampleHeight(new Vector3(x,0,z))-4;Tree(new Vector3(x,y,z),3+(float)rng.NextDouble()*4,bark,leaf,env);}
        for(int k=0;k<160;k++){float z=-5+(float)rng.NextDouble()*88;float x=TrailCenter(route,z)+(k%2==0?1:-1)*(3.3f+(float)rng.NextDouble()*5);if(Stream(z)>.25f)continue;float y=terrain.GetComponent<Terrain>().SampleHeight(new Vector3(x,0,z))-4;float size=.3f+(float)rng.NextDouble()*.7f;Ornament(PrimitiveType.Sphere,k%3==0?"River rock":"Understory shrub",new Vector3(x,y+.15f,z),new Vector3(size*1.6f,size,size),k%3==0?rock:shrub,env);}
        foreach(float z in new[]{16.3f,55.2f}){float x=TrailCenter(route,z),y=TrailHeight(route,z);for(int i=0;i<12;i++)Cube("Timber crossing plank",new Vector3(x,y-.10f,z-2.2f+i*.4f),new Vector3(4.4f,.2f,.39f),wood);for(int side=-1;side<=1;side+=2)Cube("Crossing handrail",new Vector3(x+side*2.1f,y+.65f,z),new Vector3(.14f,.14f,4.8f),wood);}
    }

    static void AddRiverBanks(Material grass){
        for(int side=-1;side<=1;side+=2){
            const int nx=32,nz=96; var v=new Vector3[(nx+1)*(nz+1)];var uv=new Vector2[v.Length];var triangles=new int[nx*nz*6];int k=0;
            for(int z=0;z<=nz;z++)for(int x=0;x<=nx;x++){
                int i=z*(nx+1)+x;float w=x/(float)nx;float zz=-15+z*1.2f;
                float xx=side*(9+w*39+Mathf.Sin(zz*.11f)*1.7f);
                float y=-2.6f+Mathf.SmoothStep(0,1,w)* (3f+7f*Mathf.PerlinNoise(xx*.055f,zz*.055f));
                v[i]=new Vector3(xx,y,zz);uv[i]=new Vector2(xx*.15f,zz*.15f);
                if(x<nx&&z<nz){int a=i,b=i+1,c=i+nx+1,d=c+1;if(side>0){triangles[k++]=a;triangles[k++]=c;triangles[k++]=b;triangles[k++]=b;triangles[k++]=c;triangles[k++]=d;}else{triangles[k++]=a;triangles[k++]=b;triangles[k++]=c;triangles[k++]=b;triangles[k++]=d;triangles[k++]=c;}}
            }
            var m=new Mesh{name="Procedural river bank"};m.vertices=v;m.uv=uv;m.triangles=triangles;m.RecalculateNormals();m.RecalculateTangents();m.RecalculateBounds();Save(m,"RiverBank"+side+".asset");
            var g=new GameObject("Procedural river bank "+side);g.AddComponent<MeshFilter>().sharedMesh=m;g.AddComponent<MeshRenderer>().sharedMaterial=grass;Static(g);
        }
    }
    static void Tree(Vector3 p,float h,Material bark,Material leaf,Transform env){
        Ornament(PrimitiveType.Cylinder,"Trunk",p+Vector3.up*h*.42f,new Vector3(.28f,h*.42f,.28f),bark,env);
        for(int i=0;i<3;i++){float w=h*(.65f-i*.12f);Ornament(PrimitiveType.Sphere,"Canopy",p+Vector3.up*h*(.65f+i*.16f)+Vector3.right*(i-1)*.25f,new Vector3(w,h*.55f,w),leaf,env);}
    }
    static void Carrot(Transform parent,Material orange,Material green,Material glow){
        var root=new GameObject("Carrot model").transform;root.SetParent(parent,false);
        // Tapered root mesh, with UVs and recalculated normals.
        int n=24;var v=new Vector3[(n+1)*3];var uv=new Vector2[v.Length];var tri=new int[n*12];int k=0;
        for(int j=0;j<3;j++)for(int i=0;i<=n;i++){float a=i*2*Mathf.PI/n;float r=j==0?.015f:j==1?.15f:.001f;int ix=j*(n+1)+i;v[ix]=new Vector3(Mathf.Cos(a)*r,-.33f+j*.25f,Mathf.Sin(a)*r);uv[ix]=new Vector2((float)i/n,j*.5f);if(j<2&&i<n){int b=ix+n+1;tri[k++]=ix;tri[k++]=b;tri[k++]=ix+1;tri[k++]=ix+1;tri[k++]=b;tri[k++]=b+1;}}
        var mesh=AssetDatabase.LoadAssetAtPath<Mesh>(Root+"/CarrotMesh.asset");if(!mesh){mesh=new Mesh{name="Carrot root"};mesh.vertices=v;mesh.uv=uv;mesh.triangles=tri;mesh.RecalculateNormals();mesh.RecalculateBounds();Save(mesh,"CarrotMesh.asset");}
        root.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;root.gameObject.AddComponent<MeshRenderer>().sharedMaterial=orange;
        for(int i=-1;i<=1;i++){var leaf=Part(root,"Leaf",new Vector3(i*.085f,.29f,0),new Vector3(.09f,.34f,.08f),green);leaf.transform.localRotation=Quaternion.Euler(0,0,-i*27);}
        var halo=Part(root,"Glow marker",new Vector3(0,-.38f,0),new Vector3(.18f,.035f,.18f),glow);
    }
    static GameObject Part(Transform parent,string name,Vector3 p,Vector3 scale,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=p;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
    static void Static(GameObject g){GameObjectUtility.SetStaticEditorFlags(g,StaticEditorFlags.ContributeGI|StaticEditorFlags.OccluderStatic|StaticEditorFlags.OccludeeStatic);}
    static GameObject Cube(string name,Vector3 p,Vector3 s,Material m){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.position=p;g.transform.localScale=s;g.GetComponent<Renderer>().sharedMaterial=m;Static(g);return g;}
    static Light LightObject(string name,LightType type,Vector3 p,float power,Color c){var l=new GameObject(name).AddComponent<Light>();l.type=type;l.transform.position=p;l.intensity=power;l.color=c;l.range=18;l.shadows=LightShadows.Soft;l.shadowBias=.05f;l.shadowNormalBias=.3f;return l;}
    static Mesh GroundMesh(){int n=12;var v=new Vector3[(n+1)*(n+1)];var uv=new Vector2[v.Length];var tr=new int[n*n*6];int q=0;for(int z=0;z<=n;z++)for(int x=0;x<=n;x++){int i=z*(n+1)+x;v[i]=new Vector3(-3+6f*x/n,.25f,-3+6f*z/n);uv[i]=new Vector2((float)x/n,(float)z/n);if(x<n&&z<n){int a=i,b=i+1,c=i+n+1,d=c+1;tr[q++]=a;tr[q++]=c;tr[q++]=b;tr[q++]=b;tr[q++]=c;tr[q++]=d;}}var mesh=new Mesh{name="Grid surface"};mesh.vertices=v;mesh.uv=uv;mesh.triangles=tr;mesh.RecalculateNormals();mesh.RecalculateTangents();mesh.RecalculateBounds();Save(mesh,"GroundMesh.asset");return mesh;}
    static void Moving(string name,Vector3 a,Vector3 d,Material m){var p=Cube(name,a,new Vector3(2.4f,.35f,1.6f),m);GameObjectUtility.SetStaticEditorFlags(p,0);var b=p.AddComponent<Rigidbody>();b.isKinematic=true;b.interpolation=RigidbodyInterpolation.Interpolate;var s=p.AddComponent<BezierPlatform>();s.body=b;s.a=a;s.b=a+new Vector3(1,.3f,0);s.c=d+new Vector3(-1,.3f,0);s.d=d;var child=new GameObject("Local frame");child.transform.SetParent(p.transform,false);var marker=GameObject.CreatePrimitive(PrimitiveType.Sphere);marker.name="Local marker";marker.transform.SetParent(child.transform,false);marker.transform.localPosition=new Vector3(.35f,.6f,0);marker.transform.localScale=Vector3.one*.13f;marker.GetComponent<Renderer>().sharedMaterial=m;Object.DestroyImmediate(marker.GetComponent<Collider>());}
    static AudioClip Tone(string name,float f,float duration){int rate=22050,n=(int)(rate*duration);var data=new float[n];for(int i=0;i<n;i++)data[i]=Mathf.Sin(2*Mathf.PI*f*i/rate)*.22f*(1-(float)i/n);string path=Root+"/"+name+".wav";using(var bw=new BinaryWriter(File.Create(path))){bw.Write(System.Text.Encoding.ASCII.GetBytes("RIFF"));bw.Write(36+n*2);bw.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt "));bw.Write(16);bw.Write((short)1);bw.Write((short)1);bw.Write(rate);bw.Write(rate*2);bw.Write((short)2);bw.Write((short)16);bw.Write(System.Text.Encoding.ASCII.GetBytes("data"));bw.Write(n*2);foreach(float s in data)bw.Write((short)(s*32767));}AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);return AssetDatabase.LoadAssetAtPath<AudioClip>(path);}
    static void SetupPost(Camera camera){var layer=camera.gameObject.AddComponent<PostProcessLayer>();layer.volumeLayer=~0;layer.volumeTrigger=camera.transform;layer.antialiasingMode=PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing;layer.subpixelMorphologicalAntialiasing.quality=SubpixelMorphologicalAntialiasing.Quality.High;var resources=AssetDatabase.LoadAssetAtPath<PostProcessResources>("Packages/com.unity.postprocessing/PostProcessing/PostProcessResources.asset");if(!resources){foreach(string guid in AssetDatabase.FindAssets("t:PostProcessResources")){resources=AssetDatabase.LoadAssetAtPath<PostProcessResources>(AssetDatabase.GUIDToAssetPath(guid));if(resources)break;}}if(resources)layer.Init(resources);var profile=ScriptableObject.CreateInstance<PostProcessProfile>();Save(profile,"PostProfile.asset");var bloom=profile.AddSettings<Bloom>();bloom.intensity.Override(.25f);bloom.threshold.Override(1f);var grade=profile.AddSettings<ColorGrading>();grade.gradingMode.Override(GradingMode.HighDefinitionRange);grade.tonemapper.Override(Tonemapper.ACES);var vignette=profile.AddSettings<Vignette>();vignette.intensity.Override(.09f);vignette.smoothness.Override(.45f);foreach(var e in profile.settings)AssetDatabase.AddObjectToAsset(e,profile);var vol=new GameObject("Global post-processing").AddComponent<PostProcessVolume>();vol.isGlobal=true;vol.sharedProfile=profile;}
    static AnimationClip Clip(string name){var c=new AnimationClip{name=name,frameRate=30};Save(c,name+".anim");return c;}
    static void Curve(AnimationClip c,string path,string prop,params Keyframe[] keys){AnimationUtility.SetEditorCurve(c,EditorCurveBinding.FloatCurve(path,typeof(Transform),prop),new AnimationCurve(keys));}
    static Animator MakeDoor(GameObject gate){var idle=Clip("DoorClosed");Curve(idle,"","localPosition.y",new Keyframe(0,1),new Keyframe(1,1));var open=Clip("DoorOpening");Curve(open,"","localPosition.y",new Keyframe(0,1,0,0),new Keyframe(1.2f,3.4f,0,0));var ctrl=AnimatorController.CreateAnimatorControllerAtPath(Root+"/Door.controller");ctrl.AddParameter("Open",AnimatorControllerParameterType.Trigger);var sm=ctrl.layers[0].stateMachine;var a=sm.AddState("Closed");a.motion=idle;var b=sm.AddState("Open");b.motion=open;sm.defaultState=a;var t=a.AddTransition(b);t.hasExitTime=false;t.duration=0;t.AddCondition(AnimatorConditionMode.If,0,"Open");var anim=gate.AddComponent<Animator>();anim.runtimeAnimatorController=ctrl;return anim;}
    static Animator MakeRig(GameObject rig,Material fur,Material white){
        var pink=Mat("Inner ears",new Color(.76f,.37f,.38f),null,null,null);var black=Mat("Eyes",new Color(.025f,.016f,.012f),null,null,null);
        var names=new[]{"Body","Head","LeftArm","RightArm","LeftLeg","RightLeg"};
        var positions=new[]{new Vector3(0,-.25f,-.12f),new Vector3(0,.05f,.35f),new Vector3(-.21f,-.38f,.28f),new Vector3(.21f,-.38f,.28f),new Vector3(-.28f,-.38f,-.32f),new Vector3(.28f,-.38f,-.32f)};
        var sizes=new[]{new Vector3(.65f,.65f,.94f),new Vector3(.48f,.48f,.52f),new Vector3(.18f,.39f,.23f),new Vector3(.18f,.39f,.23f),new Vector3(.32f,.44f,.48f),new Vector3(.32f,.44f,.48f)};
        var bones=new Transform[6];var verts=new System.Collections.Generic.List<Vector3>();var uv=new System.Collections.Generic.List<Vector2>();var weights=new System.Collections.Generic.List<BoneWeight>();var tris=new System.Collections.Generic.List<int>();var binds=new Matrix4x4[6];
        var sample=GameObject.CreatePrimitive(PrimitiveType.Sphere);var sphere=sample.GetComponent<MeshFilter>().sharedMesh;Object.DestroyImmediate(sample);
        for(int i=0;i<6;i++){var b=new GameObject(names[i]).transform;b.SetParent(rig.transform,false);b.localPosition=positions[i];bones[i]=b;binds[i]=b.worldToLocalMatrix*rig.transform.localToWorldMatrix;int off=verts.Count;foreach(var v in sphere.vertices){verts.Add(positions[i]+Vector3.Scale(v,sizes[i]));weights.Add(new BoneWeight{boneIndex0=i,weight0=1});}uv.AddRange(sphere.uv);foreach(int t in sphere.triangles)tris.Add(off+t);}
        var mesh=new Mesh{name="Rabbit skinned mesh"};mesh.SetVertices(verts);mesh.SetUVs(0,uv);mesh.SetTriangles(tris,0);mesh.boneWeights=weights.ToArray();mesh.bindposes=binds;mesh.RecalculateNormals();mesh.RecalculateBounds();mesh.RecalculateTangents();Save(mesh,"RabbitMesh.asset");var skin=rig.AddComponent<SkinnedMeshRenderer>();skin.sharedMesh=mesh;skin.bones=bones;skin.rootBone=rig.transform;skin.sharedMaterial=fur;skin.updateWhenOffscreen=true;
        for(int side=-1;side<=1;side+=2){var ear=Part(bones[1],"Long ear",new Vector3(side*.135f,.36f,-.04f),new Vector3(.16f,.58f,.15f),fur);ear.transform.localRotation=Quaternion.Euler(-12,0,-side*13);var inner=Part(ear.transform,"Inner ear",new Vector3(0,0,.39f),new Vector3(.59f,.79f,.23f),pink);Part(bones[1],"Eye",new Vector3(side*.195f,.05f,.13f),new Vector3(.11f,.13f,.12f),black);Part(bones[1],"Cheek",new Vector3(side*.09f,-.10f,.22f),new Vector3(.2f,.17f,.18f),white);}
        Part(bones[1],"Nose",new Vector3(0,-.045f,.30f),new Vector3(.10f,.075f,.07f),pink);Part(bones[0],"White tail",new Vector3(0,.03f,-.48f),Vector3.one*.29f,white);
        var idle=WalkClip("Idle",0,1);var walk=WalkClip("Walk",22,.55f);var run=WalkClip("Run",36,.32f);var ctrl=AnimatorController.CreateAnimatorControllerAtPath(Root+"/Rabbit.controller");ctrl.AddParameter("Speed",AnimatorControllerParameterType.Float);var sm=ctrl.layers[0].stateMachine;var state=sm.AddState("Locomotion");sm.defaultState=state;var tree=new BlendTree{name="Idle Walk Run",blendType=BlendTreeType.Simple1D,blendParameter="Speed",useAutomaticThresholds=false};AssetDatabase.AddObjectToAsset(tree,ctrl);tree.AddChild(idle,0);tree.AddChild(walk,.5f);tree.AddChild(run,1);state.motion=tree;var anim=rig.AddComponent<Animator>();anim.runtimeAnimatorController=ctrl;return anim;
    }
    static AnimationClip WalkClip(string name,float angle,float length){var c=Clip(name);foreach(string path in new[]{"LeftArm","RightArm","LeftLeg","RightLeg"}){float a=angle*(path.EndsWith("Arm")?1:-1);Curve(c,path,"localEulerAnglesRaw.x",new Keyframe(0,a),new Keyframe(length/2,-a),new Keyframe(length,a));}Curve(c,"Body","localPosition.y",new Keyframe(0,-.25f),new Keyframe(length/2,-.25f+angle*.003f),new Keyframe(length,-.25f));var settings=AnimationUtility.GetAnimationClipSettings(c);settings.loopTime=true;AnimationUtility.SetAnimationClipSettings(c,settings);return c;}
}
