using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TimeStopSystem : MonoBehaviour
{
    public float timepause_duration=0.1f; //default set paude time duration
    float pausetime; //the pause time for the effect to use
    float previoustimescale; //the timescale before the pause effect

    //call externally to start pasueeffect use dm<0 to use default pause time
    public void DoPause(float dm = -1)
    {
        pausetime=dm;
        if(pausetime<=0)pausetime=timepause_duration;
        previoustimescale=Time.timeScale;

        StopAllCoroutines();
        StartCoroutine(PauseCorutine());
    }

    private IEnumerator PauseCorutine()
    {
       Time.timeScale=0;
       yield return new WaitForSecondsRealtime(pausetime);
       Time.timeScale=previoustimescale;
    }

    public void StopPause()
    {
        StopAllCoroutines();
        if(previoustimescale<=0)previoustimescale=1;
        Time.timeScale=previoustimescale;
    }
}
