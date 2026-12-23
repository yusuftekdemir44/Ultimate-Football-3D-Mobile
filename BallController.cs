using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class BallController:MonoBehaviour{
 public Rigidbody rb;public float passPower=8,shotPower=17,lift=.15f;
 void Awake(){if(!rb)rb=GetComponent<Rigidbody>();}
 public void Kick(Vector3 dir,float power,float loft){if(dir.sqrMagnitude<.01f)return;rb.AddForce((dir.normalized+Vector3.up*loft).normalized*power,ForceMode.Impulse);}
 public void Pass(Vector3 d){Kick(d,passPower,.03f);}public void Shoot(Vector3 d){Kick(d,shotPower,lift);}
 public void PassTo(Transform t){if(t)Pass(t.position-transform.position);}
}
