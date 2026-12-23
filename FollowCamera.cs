using UnityEngine;
public class FollowCamera:MonoBehaviour{
 public Transform target;public Vector3 offset=new Vector3(0,4,-7);public float smooth=6;
 void LateUpdate(){if(!target)return;transform.position=Vector3.Lerp(transform.position,target.position+target.TransformDirection(offset),smooth*Time.deltaTime);transform.LookAt(target.position+Vector3.up*1.2f);}
}
