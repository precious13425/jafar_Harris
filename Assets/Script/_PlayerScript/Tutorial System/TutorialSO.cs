using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName ="TutorialSystem/tutorial")]
public class TutorialSO : ScriptableObject
{
    public List<tut_Dialogue>allDialogues;

    public tut_Dialogue getdialogue(int id)=>id<allDialogues.Count && allDialogues.Count>0?
    allDialogues[id]:null;

    public static Action<int> OntutCall;
    public void CallTutorial(int id)
    {
        OntutCall?.Invoke(id);
    }

}
