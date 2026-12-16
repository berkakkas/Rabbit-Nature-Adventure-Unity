using UnityEngine;
public class SpinHazard : MonoBehaviour
{
    public PlatformGame game;
    public float speed=60;
    void Update(){if(game.Playing)transform.rotation*=Quaternion.AngleAxis(speed*Time.deltaTime,Vector3.up);}
    void OnTriggerEnter(Collider other){if(other.attachedRigidbody==game.player)game.Respawn();}
}
