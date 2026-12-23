using UnityEngine;
// Spawns placeholder capsules in formation positions. Replace prefab with rigged footballer model.
public class TeamSpawner:MonoBehaviour{
 public GameObject playerPrefab;public Transform homeRoot,awayRoot;public float fieldLength=90,fieldWidth=55;
 public void SpawnTeams(){
  Spawn(homeRoot,true);Spawn(awayRoot,false);
 }
 void Spawn(Transform root,bool home){
  if(!root||!playerPrefab)return;
  Vector3[] positions={new Vector3(0,-24,0),new Vector3(-20,-10,0),new Vector3(-7,-12,0),new Vector3(7,-12,0),new Vector3(20,-10,0),new Vector3(-22,3,0),new Vector3(-8,4,0),new Vector3(8,4,0),new Vector3(22,3,0),new Vector3(-8,17,0),new Vector3(8,17,0)};
  foreach(var p in positions){Vector3 pos=new Vector3(p.x,0,home?p.z:p.z+ (home?-0:0));if(!home)pos.z=-p.z;Instantiate(playerPrefab,root.TransformPoint(pos),root.rotation,root);}
 }
}
