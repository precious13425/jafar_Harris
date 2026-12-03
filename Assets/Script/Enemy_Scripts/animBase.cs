using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class animBase : MonoBehaviour
{
    [SerializeField]public UnityEvent AnimEventCall,OnAnimEnd;
    public System.Action OnAnimCall,mid_animCall;
    public Animator anim;
    public string idlestring,movestring,hitstring;

    [SerializeField] bool isperformingaction;
    [SerializeField]float locktime=0.7f,eventcalltme=0.4f;
    WaitForSeconds waittime;

    private void Start() {
        waittime=new WaitForSeconds(locktime);
    }

    public void PlayAnim(string animname)
    {
        if(string.IsNullOrEmpty(animname))
        return;

         if(isperformingaction)
         return;
        isperformingaction=true;
        anim.Play(animname);
        //AnimEventCall?.Invoke();

        StopAllCoroutines();
        StartCoroutine(LockState());
        StartCoroutine(midCall());
        Debug.LogWarning("fulcin error");
    }

    public void PlayAnim(string animname,System.Action endarg)
    {
        OnAnimCall=endarg;
        PlayAnim(animname);
      
    }

    IEnumerator LockState()
    {
       
        yield return locktime;
        OnAnimEnd?.Invoke();
    }
  
IEnumerator midCall()
    {
       
        yield return new WaitForSeconds(eventcalltme);
        AnimEventCall?.Invoke();
        mid_animCall?.Invoke();
        mid_animCall=null;
    }
  

    public void PlayIdle()
    {
        if(string.IsNullOrEmpty(idlestring))
        return;
         if(isperformingaction)
        return;
        anim.Play(idlestring);
    }

     public void PlayMove()
    {
         if(isperformingaction)
        return;
        anim.Play(movestring);
        
        // if(string.IsNullOrEmpty(movestring))
        // return;
        //  if(isperformingaction)
        // return;
        // anim.Play(movestring);
    }

      public void PlayHit()
    {
         if(isperformingaction)
        return;
        anim.Play(hitstring);
        isperformingaction=true;
        
       
        StopAllCoroutines();
        StartCoroutine(LockState());
        Debug.LogWarning("fulcin error");
    }


    public void PlayEvent()
    {
        OnAnimCall?.Invoke();
        OnAnimCall=null;
    }

    public void ResetAnim()
    {
        isperformingaction=false;
        OnAnimCall?.Invoke();
        OnAnimCall=null;
    }

    void OnDisable()
    {
        StopAllCoroutines();
    }
    void OnDestroy()
    {
        StopAllCoroutines();
    }
}
