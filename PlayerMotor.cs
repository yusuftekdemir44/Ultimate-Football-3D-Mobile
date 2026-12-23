using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerMotor:MonoBehaviour{
 public float speed=5f,sprintMultiplier=1.5f,turn=12f; public Transform cam;
 CharacterController cc; Vector2 input; bool running;
 void Awake(){cc=GetComponent<CharacterController>();}
 public void SetMove(Vector2 v){input=Vector2.ClampMagnitude(v,1);}
 public void SetSprint(bool v){running=v;}
 void Update(){Vector3 f=cam?cam.forward:Vector3.forward,r=cam?cam.right:Vector3.right;f.y=0;r.y=0;f.Normalize();r.Normalize();Vector3 d=f*input.y+r*input.x;
 if(d.sqrMagnitude>.01f){transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),turn*Time.deltaTime);cc.Move(d.normalized*speed*(running?sprintMultiplier:1)*Time.deltaTime);}cc.Move(Vector3.down*9.81f*Time.deltaTime);}
}
