using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class GameOver_System : MonoBehaviour
{
   [Header("Game over and world info")]
   public GameObject Information_UI;
   public TMP_Text gem_rewardtext;
   public float wait_time=3;
    public Button QuitBtn,ReplayBtn;
    public UnityEvent OnQuitGame,OnReplay;


    void Start()
    {
        
        if (ReplayBtn)
        {
            ReplayBtn.onClick.AddListener(CallReplay);
        }

        if (QuitBtn)
        {
            QuitBtn.onClick.AddListener(CallQuit);
        }

    
    }

   
  public void Open()
    {
        if(!Information_UI)
        return;
        Information_UI.SetActive(true);
        PauseSystem.Free_Cursor();
    }

    public void Close()
    {
         if(!Information_UI)
        return;
        Information_UI.SetActive(false);
        PauseSystem.Lock_Cursor();
    }

    public void Setup(string v)
    {
        if(!gem_rewardtext)
        return;
        gem_rewardtext.text=$"{v}";
    }

    private void CallQuit() => OnQuitGame?.Invoke();

    private void CallReplay() => OnReplay?.Invoke();


}
