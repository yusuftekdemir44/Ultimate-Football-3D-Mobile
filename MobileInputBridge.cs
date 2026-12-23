using UnityEngine;
public class MobileInputBridge:MonoBehaviour{
 public PlayerMotor player;public BallController ball;public Transform aim;
 public void Move(Vector2 v){if(player)player.SetMove(v);}public void SprintDown(){if(player)player.SetSprint(true);}public void SprintUp(){if(player)player.SetSprint(false);}
 public void Pass(){if(ball&&aim)ball.Pass(aim.position-ball.transform.position);}public void Shoot(){if(ball&&aim)ball.Shoot(aim.position-ball.transform.position);}
}
