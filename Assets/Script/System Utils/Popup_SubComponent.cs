using TMPro;
using UnityEngine;

public class Popup_SubComponent:MonoBehaviour
{
    //this calls the popup from the popup manager to spawn the pop up object
    Vector3 spawnpos;
    [SerializeField]Transform popup_comp;
    public Vector3 offset=Vector3.up;
    [ColorUsage(true,true)]
    public Color damagecolor;
    public void CallPopUp(string msg,Vector3 pos)
    {
        spawnpos=pos;

       CallPopUpEvent(msg,damagecolor); 
    }
   
    void CallPopUpEvent(string msg,Color dcolor)
    {
      //  PopUPManager.Do_DamagePopup("",spawnpos);
     var damagedealer= DamagePopup.spawnPopup(popup_comp.transform);
     
        if (damagedealer)
        {
            damagedealer.Setup(msg);
          //  damagedealer.GetComponent<TMP_Text>().vertexc=dcolor;
            float xval=Random.Range(-0.5f,0.5f);
             damagedealer.transform.position=transform.position+new Vector3(xval,0,0)+offset;
            
    }
    }

   
}