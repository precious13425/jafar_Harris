using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Button_jafar : MonoBehaviour
{
    public GameObject RootObj;
    public TMP_Text mainText,subText,buttontext;
    public Image selectedImage;



    public void SetUp(string msg="")
    {
        if(!RootObj)
        return;

        mainText.text=$"{msg}";
        RootObj.SetActive(true);
    }
    public void SetMainText(string msg)=>mainText.text=$"{msg}";
     public void SetButtonText(string msg)=>buttontext.text=$"{msg}";
      public void SetSubText(string msg)=>subText.text=$"{msg}";

      public void SetSelected(bool data)
    {
        if(!selectedImage)
        return;
        selectedImage.enabled=data;
    }
      public void SetSelected_Color(Color data)
    {
        if(!selectedImage)
        return;
        selectedImage.color=data;
    }
}
