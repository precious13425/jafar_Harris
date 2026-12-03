using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PopUPManager : Jf_Singleton<PopUPManager>
{
    public Transform PopupPrefab;
    public Transform SpawnParent;


    void DoPopUp_UI(string newmsg,Vector3 sp_pos)
    {
        var newpos=Camera.main.WorldToScreenPoint(sp_pos);
       var spawnedprefab= PopupPrefab.SpawnAt(newpos);
       if(SpawnParent)
        spawnedprefab.parent=SpawnParent;

    
    }

    void DoPopUp(string newmsg,Vector3 sp_pos)
    {
       var spawnedprefab= PopupPrefab.SpawnAt(sp_pos);
    }


    public static void Do_DamagePopup(string tipMsg,Vector3 sp_position)
    {
        ins.DoPopUp(tipMsg,sp_position);
    }

}
