using UnityEngine;
public class CoinPickup : MonoBehaviour
{
    public PlatformGame game;
    Vector3 origin, size;
    bool collected;
    void Start(){origin=transform.localPosition; size=transform.localScale;}
    void Update(){float dt=Time.deltaTime; transform.localPosition=Vector3.MoveTowards(transform.localPosition,origin+Vector3.up*Mathf.Sin(Time.time*2)*.16f,dt*2); transform.localRotation=transform.localRotation*Quaternion.AngleAxis(100*dt,Vector3.up); transform.localScale=Vector3.Lerp(transform.localScale,size*(1+.08f*Mathf.Sin(Time.time*3)),dt*8);}
    void OnTriggerEnter(Collider other){if(!collected && other.attachedRigidbody==game.player){collected=true;game.Collect(transform.position);Destroy(gameObject);}}
}
