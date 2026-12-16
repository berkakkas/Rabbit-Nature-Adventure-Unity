using UnityEngine;
public class Checkpoint : MonoBehaviour
{
    public PlatformGame game;
    public Vector3 spawn;
    void OnTriggerEnter(Collider other){if(other.attachedRigidbody==game.player)game.SetCheckpoint(spawn,gameObject.name);}
}
