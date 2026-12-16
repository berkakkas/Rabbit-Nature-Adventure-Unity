using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.PostProcessing;

public class PlatformGame : MonoBehaviour
{
    public Rigidbody player;
    public Camera view;
    public Animator character, door;
    public Transform visual, water;
    public Material waterMaterial;
    public AudioSource audioSource;
    public AudioClip pickup, jump;
    public ParticleSystem sparks;
    [Header("Jump settings")]
    [SerializeField, UnityEngine.Min(0.1f)] float jumpSpeed = 6.5f;
    [SerializeField, UnityEngine.Min(1f)] float gravityMultiplier = 1.5f;
    [Header("Movement")]
    [SerializeField] float walkSpeed = 4f, runSpeed = 6f;
    public Light sun;
    bool debugOpen, shadows = true;
    float fps;
    public int coins;
    public int totalCoins=12;
    public int deaths;
    public string checkpoint="Start";
    bool playing, won, celebrating, jumpRequested, doorOpened;
    [Header("Finish door")]
    [SerializeField] float doorLift = 2.8f;
    [SerializeField] float doorOpenDuration = 1.2f;
    [SerializeField] float doorApproachDistance = 5f;
    Vector3 doorClosedPosition;
    bool doorFullyOpen;
    Vector2 move;
    Vector3 spawn;
    string selected = "";
    public bool Playing => playing && !won && !celebrating;
    void Start() {
        spawn = player.position;
        if (!door) {
            var gate = GameObject.Find("Exit door");
            if (gate) door = gate.GetComponent<Animator>();
        }
        if (door) {
            doorClosedPosition = door.transform.localPosition;
            // Prevent the Animator from overwriting the scripted lift.
            door.enabled = false;
            foreach (var col in door.GetComponentsInChildren<Collider>(true)) col.enabled = false;
        }
        Time.timeScale = 0;
    }
    void Update()
    {
        var k = Keyboard.current;
        fps = Mathf.Lerp(fps, 1f / Mathf.Max(Time.unscaledDeltaTime, .0001f), .08f);
        if(k == null) return;
        if(k.f1Key.wasPressedThisFrame) debugOpen = !debugOpen;
        if(k.rKey.wasPressedThisFrame) Restart();
        if(!Playing) return;
        move = new Vector2((k.dKey.isPressed || k.rightArrowKey.isPressed ? 1 : 0)-(k.aKey.isPressed || k.leftArrowKey.isPressed ? 1 : 0), (k.wKey.isPressed || k.upArrowKey.isPressed ? 1 : 0)-(k.sKey.isPressed || k.downArrowKey.isPressed ? 1 : 0));
        move = Vector2.ClampMagnitude(move,1);
        if(k.spaceKey.wasPressedThisFrame) jumpRequested = true;
        if(k.cKey.wasPressedThisFrame) view.orthographic = !view.orthographic;
        if(k.escapeKey.wasPressedThisFrame) { playing=false; Time.timeScale=0; }
        if(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Physics.Raycast(view.ScreenPointToRay(Mouse.current.position.ReadValue()),out RaycastHit hit,100)) selected=hit.collider.gameObject.name;
        character.SetFloat("Speed",move.magnitude * (k.leftShiftKey.isPressed ? 1f : .5f),.12f,Time.deltaTime);
        if(move.sqrMagnitude>.01f) visual.rotation=Quaternion.Slerp(visual.rotation,Quaternion.LookRotation(new Vector3(move.x,0,move.y)),Time.deltaTime*12);
        waterMaterial.mainTextureOffset = new Vector2(Time.time*.06f,Time.time*.025f);
        if(player.position.y < -1.5f) Respawn();
        if(door && player.position.z >= door.transform.position.z - doorApproachDistance) OpenDoor();
        if(player.position.z >= 80f && player.position.y > -0.5f) Finish();
    }
    void FixedUpdate()
    {
        if(!Playing || !player || player.isKinematic) return;
        var k=Keyboard.current; float speed=k!=null && k.leftShiftKey.isPressed ? runSpeed : walkSpeed;
        Vector3 v=player.linearVelocity; player.linearVelocity=new Vector3(move.x*speed,v.y,move.y*speed);
        if(jumpRequested && player.linearVelocity.y <= .2f && Physics.SphereCast(player.position, .25f, Vector3.down, out RaycastHit hit, .57f, ~(1<<8), QueryTriggerInteraction.Ignore)) { player.AddForce(Vector3.up*(jumpSpeed-player.linearVelocity.y),ForceMode.VelocityChange); audioSource.PlayOneShot(jump); }
        if(player.useGravity) player.AddForce(Physics.gravity * (gravityMultiplier-1f), ForceMode.Acceleration);
        jumpRequested=false;
    }
    void LateUpdate() { if(celebrating || won) return; if(player) view.transform.position=Vector3.Lerp(view.transform.position,player.position+new Vector3(0,2.8f,-5.7f),1-Mathf.Exp(-6*Time.unscaledDeltaTime)); }
    public void Collect(Vector3 p) { coins++; audioSource.PlayOneShot(pickup); sparks.transform.position=p; sparks.Emit(25); }
    void OpenDoor() {
        if (doorOpened) return;
        doorOpened = true;
        if (door) StartCoroutine(LiftDoor());
        else doorFullyOpen = true;
    }
    IEnumerator LiftDoor() {
        Transform gate = door.transform;
        Vector3 target = doorClosedPosition + Vector3.up * doorLift;
        float elapsed = 0f;
        float duration = Mathf.Max(.1f, doorOpenDuration);
        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / duration));
            gate.localPosition = Vector3.Lerp(doorClosedPosition, target, t);
            yield return null;
        }
        gate.localPosition = target;
        doorFullyOpen = true;
    }
    public void Finish() {
        if(!Playing) return;
        celebrating = true;
        move = Vector2.zero; jumpRequested = false;
        OpenDoor();
        if(!player.isKinematic) {
            player.linearVelocity = Vector3.zero;
            player.angularVelocity = Vector3.zero;
            player.collisionDetectionMode = CollisionDetectionMode.Discrete;
            player.isKinematic = true;
        }
        if(character) character.SetFloat("Speed",0f);
        StartCoroutine(VictorySequence());
    }
    IEnumerator VictorySequence() {
        while (!doorFullyOpen) yield return null;
        Vector3 basePos = visual.localPosition;
        Quaternion baseRot = visual.rotation;
        Vector3 cameraStart = view.transform.position;
        Quaternion cameraRot = view.transform.rotation;
        view.orthographic = false;
        Vector3 cameraEnd = player.position + new Vector3(2.8f,1.7f,3.2f);
        Quaternion cameraEndRot = Quaternion.LookRotation(player.position + Vector3.up * .25f - cameraEnd);
        if(sparks) { sparks.transform.position = player.position + Vector3.up * .4f; sparks.Emit(65); }
        if(audioSource && pickup) audioSource.PlayOneShot(pickup);
        float t=0f; bool second=false;
        while(t<2.4f) {
            t += Time.unscaledDeltaTime;
            float p = Mathf.Clamp01(t/2.4f);
            float hop = t < 1.6f ? Mathf.Abs(Mathf.Sin(t/0.8f*Mathf.PI)) * .48f : 0f;
            visual.localPosition = basePos + Vector3.up * hop;
            visual.rotation = Quaternion.Slerp(baseRot, Quaternion.LookRotation(new Vector3(2.8f,0,3.2f)), Mathf.SmoothStep(0f,1f,p));
            float ease = Mathf.SmoothStep(0f,1f,Mathf.Clamp01(t/1.2f));
            view.transform.position = Vector3.Lerp(cameraStart,cameraEnd,ease);
            view.transform.rotation = Quaternion.Slerp(cameraRot,cameraEndRot,ease);
            if(!second && t>=.8f) { second=true; if(sparks) sparks.Emit(45); if(audioSource && pickup) audioSource.PlayOneShot(pickup); }
            yield return null;
        }
        visual.localPosition = basePos;
        celebrating=false; won=true; Time.timeScale=0;
    }
    public void SetCheckpoint(Vector3 position,string label){spawn=position;checkpoint=label;}
    public void Respawn(){if(!Playing)return;deaths++;player.position=spawn;if(!player.isKinematic){player.linearVelocity=Vector3.zero;player.angularVelocity=Vector3.zero;}}
    void Restart(){ Time.timeScale=1; SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); }
    void OnGUI()
    {
        GUI.Box(new Rect(12,12,320,110),"Carrots: "+coins+" / "+totalCoins+" | Falls: "+deaths+"\nCheckpoint: "+checkpoint+"\nC: camera | R: restart\nSelected: "+selected);
        if(debugOpen) {
            GUILayout.BeginArea(new Rect(Screen.width-290, 12, 278, 260), GUI.skin.box);
            GUILayout.Label("GRAPHICS LAB  |  F1");
            GUILayout.Label($"FPS: {fps:0}");
            bool next = GUILayout.Toggle(shadows, "Real-time shadows");
            if(next != shadows) { shadows = next; QualitySettings.shadows = shadows ? ShadowQuality.All : ShadowQuality.Disable; }
            RenderSettings.fog = GUILayout.Toggle(RenderSettings.fog, "Atmospheric fog");
            var post = view.GetComponent<PostProcessLayer>();
            if(post) post.enabled = GUILayout.Toggle(post.enabled, "Post-processing");
            view.orthographic = GUILayout.Toggle(view.orthographic, "Orthographic projection");
            if(sun) { GUILayout.Label($"Sun intensity: {sun.intensity:0.00}"); sun.intensity=GUILayout.HorizontalSlider(sun.intensity,0f,2f); }
            GUILayout.EndArea();
        }
        if(celebrating) { GUI.Box(new Rect(Screen.width/2f-110,20,220,42),"FINISH!"); return; }
        if(Playing) return;
        float x=Screen.width/2f-155,y=Screen.height/2f-110;
        GUI.Box(new Rect(x,y,310,220),won?"LEVEL COMPLETE!":"Rabbit Run - Forest Platformer");
        if(won) GUI.Label(new Rect(x+18,y+35,280,75),"Congratulations!\nCarrots collected: "+coins+" / "+totalCoins+"\nFalls: "+deaths);
        else GUI.Label(new Rect(x+18,y+35,280,75),"WASD / arrows: move\nSpace: jump | Shift: run\nC: camera | F1: graphics | Esc: menu");
        if(!won && GUI.Button(new Rect(x+30,y+115,250,32),"Play / Resume")){playing=true;Time.timeScale=1;}
        if(GUI.Button(new Rect(x+30,y+150,250,32),"Restart")) Restart();
    }
}
