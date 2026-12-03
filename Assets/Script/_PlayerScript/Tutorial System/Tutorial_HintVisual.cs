using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Tutorial_HintVisual : Jf_Singleton<Tutorial_HintVisual>
{
    public GameObject rootobj;
    public TMP_Text messagetext;
    public float showtime=3;
    string messagestring;
    float timer=0;

    void Show(string msg,float time=3)
    {
        if(string.IsNullOrEmpty(msg))
        return;

        messagestring=msg;
        timer=time<=0?showtime:time;
        messagetext.text=$"{messagestring}";
        rootobj.SetActive(true);
        StaticUpdater.DelayedCall(()=>{if(rootobj!=null)rootobj.SetActive(false);},timer);
    }

    public static void DOShow(string msd, float timer = -4) => Tutorial_HintVisual.ins.Show(msd, timer);

}


