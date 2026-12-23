using UnityEngine;using UnityEngine.UI;
public class MatchManager:MonoBehaviour{
 public int home,away;public float realDuration=360;float elapsed;public Text score,time;public bool paused;
 void Start(){RefreshScore();}
 void Update(){if(paused||elapsed>=realDuration)return;elapsed+=Time.deltaTime;if(time)time.text=Mathf.FloorToInt(elapsed/realDuration*90).ToString("00")+"'";}
 public void HomeGoal(){home++;RefreshScore();}public void AwayGoal(){away++;RefreshScore();}
 void RefreshScore(){if(score)score.text=home+" - "+away;}
 public void Pause(bool p){paused=p;}public void ResetMatch(){home=away=0;elapsed=0;RefreshScore();}
}
