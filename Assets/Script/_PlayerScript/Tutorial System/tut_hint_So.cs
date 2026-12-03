using UnityEngine;

[CreateAssetMenu]
public class tut_hint_So : ScriptableObject
{
    public float timer=-1;
    public void SendMessagewithTime(string d)
    {
        Tutorial_HintVisual.DOShow(d,timer);
    }
}


