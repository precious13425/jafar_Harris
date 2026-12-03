using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu]
public class GameUI_Event : ScriptableObject
{
  
    public void PauseGame(){PauseSystem.Pause();}
    public void ResumeGame()=>PauseSystem.Resume();

    public void ToogleGame()=>PauseSystem.Toggle();
    public void OnRaiseQuit(){
    
        LevelLoad_System.FadeInScene(0);
    }

}
