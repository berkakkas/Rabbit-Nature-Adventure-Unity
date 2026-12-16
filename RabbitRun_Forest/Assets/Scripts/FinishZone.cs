using UnityEngine;
public class FinishZone : MonoBehaviour
{
    public PlatformGame game;
    void Awake(){var box=GetComponent<BoxCollider>();if(box)box.isTrigger=true;}
    void OnTriggerEnter(Collider other){Check(other);}
    void OnTriggerStay(Collider other){Check(other);}
    void Check(Collider other){if(game && other.attachedRigidbody == game.player)game.Finish();}
}
