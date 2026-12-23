using UnityEngine;
// Placeholder AI: chase ball, face goal. Production 11v11 tactical behavior is not included.
public class SimpleFootballAI:MonoBehaviour{
 public Transform ball,goal;public float speed=3.2f,stopDistance=1.7f;
 void Update(){if(!ball)return;Vector3 target=ball.position;if(goal&&Vector3.Distance(transform.position,ball.position)<6)target=Vector3.Lerp(ball.position,goal.position,.2f);target.y=transform.position.y;Vector3 d=target-transform.position;
 if(d.magnitude>stopDistance){transform.position+=d.normalized*speed*Time.deltaTime;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),7*Time.deltaTime);}}
}
