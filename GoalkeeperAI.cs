using UnityEngine;
// Basic goalkeeper positioning placeholder. Needs animation, goal bounds and save logic.
public class GoalkeeperAI:MonoBehaviour{
 public Transform ball;public float moveSpeed=2.5f;public float xLimit=2.8f;
 void Update(){if(!ball)return;Vector3 p=transform.position;p.x=Mathf.Clamp(ball.position.x,-xLimit,xLimit);p.z=Mathf.Lerp(p.z,ball.position.z,.02f);transform.position=Vector3.MoveTowards(transform.position,p,moveSpeed*Time.deltaTime);}
}
