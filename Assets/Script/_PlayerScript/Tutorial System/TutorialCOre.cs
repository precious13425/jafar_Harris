using System;
using UnityEngine;

public class TutorialCOre
{
   
}

[Serializable]
public class tut_data
{
    public bool hascalled;
    public string call1,call2;
     public tut_data(tut_Dialogue data)
    {
        if(data==null)
        return ;

        hascalled=false;
        call1=data.dialogue1;
        call2=data.dialogueFinal;
    }
}


[Serializable]
public class tut_Dialogue
{
    public Sprite icon;
    [TextArea(3,5)]
    public string dialogue1,dialogueFinal;

   
}