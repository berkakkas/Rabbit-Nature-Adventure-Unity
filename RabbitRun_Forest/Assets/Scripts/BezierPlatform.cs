using UnityEngine;
public class BezierPlatform : MonoBehaviour
{
    public Vector3 a,b,c,d;
    public Rigidbody body;
    public static Vector3 Curve(Vector3 a,Vector3 b,Vector3 c,Vector3 d,float t){return Vector3.Lerp(Vector3.Lerp(Vector3.Lerp(a,b,t),Vector3.Lerp(b,c,t),t),Vector3.Lerp(Vector3.Lerp(b,c,t),Vector3.Lerp(c,d,t),t),t);}
    Rigidbody passenger;
    void FixedUpdate(){Vector3 next=Curve(a,b,c,d,Mathf.PingPong(Time.time*.25f,1));if(passenger)passenger.position+=next-body.position;body.MovePosition(next);}
    void OnCollisionStay(Collision c){if(c.rigidbody && !c.rigidbody.isKinematic && c.transform.position.y>transform.position.y+.3f)passenger=c.rigidbody;}
    void OnCollisionExit(Collision c){if(c.rigidbody==passenger)passenger=null;}
}
