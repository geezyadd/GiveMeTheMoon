// Piecewise linear FI01 B curves. Input is HP loss in percentage points.
float ramp01(float x,float a,float b){return saturate((x-a)/(b-a));}
float globalLoss(float x){
 return 5*ramp01(x,10,25)+7*ramp01(x,25,40)+8*ramp01(x,40,50)+15*ramp01(x,50,65)
  +20*ramp01(x,65,80)+17*ramp01(x,80,90)+13*ramp01(x,90,95)+10*ramp01(x,95,100);
}
float2 profile01(float x){
 return float2(.25,.075)*ramp01(x,0,.01)+float2(.05,.025)*ramp01(x,.01,5)
 +float2(.12,.03)*ramp01(x,5,10)+float2(.16,.04)*ramp01(x,10,20)
 +float2(.17,.06)*ramp01(x,20,35)+float2(.11,.06)*ramp01(x,35,50)+float2(.09,.07)*ramp01(x,50,80);
}
float3 unit01(float3 x){return x*rsqrt(max(dot(x,x),1e-12));}
void impact(float3 p,float4 hit,inout float remain,inout float chip){
 if(hit.w<=0)return;
 float2 curve=profile01(hit.w);
 float3 v=p-hit.xyz;
 float t=length(v)/max(.000001,curve.y*_State.z);
 float side=smoothstep(.05,.52,dot(unit01(p),unit01(hit.xyz)));
 remain*=1-curve.x*(1-smoothstep(.2,1,t))*side;
 // Compact impact core, independent of the projection frequency.
 float progress=smoothstep(0,76,hit.w);
 float3 q=abs(v)/(1+progress*1.23);
 float r=max(max(q.x,q.y),max(q.z,.61*(q.x+q.y+q.z)));
 chip=max(chip,saturate(1.6-65*r)*smoothstep(0,5,hit.w)*(.335+.44*progress));
}
