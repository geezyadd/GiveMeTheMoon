using UnityEngine;
namespace Postlaxy.Vehicles {
[System.Serializable] public struct GDFrame { public Vector3 p; public Quaternion q; }
[System.Serializable] public class GDTrack { public int index,channel; public GDFrame[] frames; }
[ExecuteAlways]
public sealed class GemDealer : MonoBehaviour {
 [Range(0,1)] public float fold,frontDoor,rearDoor,cargo,scaleLoad,wipers;
 [Range(0,9999)] public int price=84;
 [HideInInspector] public Transform[] parts;
 [HideInInspector] public GDTrack[] tracks;
 [HideInInspector] public Renderer priceDisplay;
 MaterialPropertyBlock block;
 int last=-1;
 Vector4 previous; Vector2 previousExtra;
 public void Apply(){
  if(!priceDisplay || tracks==null)return;
  foreach(var t in tracks){
   float value=t.channel switch{0=>fold,1=>frontDoor,2=>rearDoor,3=>cargo,4=>scaleLoad,_=>wipers};
   float f=Mathf.Clamp01(value)*(t.frames.Length-1);
   int i=Mathf.Min((int)f,t.frames.Length-2);
   var a=t.frames[i];var b=t.frames[i+1];
   parts[t.index].SetLocalPositionAndRotation(Vector3.Lerp(a.p,b.p,f-i),Quaternion.Slerp(a.q,b.q,f-i));
  }
  block??=new MaterialPropertyBlock();
  priceDisplay.GetPropertyBlock(block);
  block.SetFloat("_Price",Mathf.Clamp(price,0,9999));
  priceDisplay.SetPropertyBlock(block);
  last=price;previous=new Vector4(fold,frontDoor,rearDoor,cargo);previousExtra=new Vector2(scaleLoad,wipers);
 }
 void OnEnable()=>Apply();
 void LateUpdate(){
  if(last!=price||previous!=new Vector4(fold,frontDoor,rearDoor,cargo)||previousExtra!=new Vector2(scaleLoad,wipers)) Apply();
 }
}
}
