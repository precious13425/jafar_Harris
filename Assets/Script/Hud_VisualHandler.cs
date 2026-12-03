using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using UnityEngine.UI;
using UnityEngine.Events;

public class Hud_VisualHandler : MonoBehaviour
{
     [Header("player data and event")]
   [SerializeField] Player_SO player_so;
   [SerializeField]GameUI_Event uiEvents;
   [SerializeField]Progression_data progression_Data;
   [SerializeField]Gamdata_SO gamdata_SO;
   [Space]
   [Header("Player Hud Ui")]
    public Slider healthslider;
    public TMP_Text healthtext;
    public CanvasGroup DamageHud;
   public DialoguePanel bulletText,cointext;
    public float fadetime=3;
    BarAnimator barAnimator=new BarAnimator();

    Coroutine healthfade;
   [Space]
     public GameEvent OnPlayerHurt;

   
   [Space]
   [Header("PauseMenu")]
   public GameObject PauseMenu;
   [SerializeField] bool ispaused;


   public DialoguePanel FullwindowOpen;
   
   void HandlePause(bool v)
    {
        ispaused=v;

        if (!PauseMenu)
        return;

        
            PauseMenu.SetActive(ispaused);
        if (ispaused)
        {
            PauseSystem.Free_Cursor();
        }
        else
        {
            PauseSystem.Lock_Cursor();
        }
        
    }


    public GameOver_System gameoversys;
   [SerializeField] bool isover;


    IEnumerator Start()
    {
        yield return null;
        //Show_Information("Wave Started");

        OnPlayerHurt.Register(HandleHurt);

        GameDirector.ins.OnStateChange+=HandleStateChange;
        gamdata_SO.OnBulletChange+=BulletChanged;
        gamdata_SO.OnCoinChange+=coinchange;
        barAnimator.OnValueChanged+=UpdateHealth;
        
       // uiEvents.Onpause+=HandlePause;
        PauseSystem.OnPauseChanged+=HandlePause;

        HandleStateChange(GameDirector.GameSate.calm);
        BulletChanged();
        coinchange();
        barAnimator.AnimateTo(1,.5f);
        if (DamageHud)
        {
            DamageHud.gameObject.SetActive(false);
        }

       

      
    }

   


    private void coinchange()
    {
         if(isover)
        return;

       
        
        if(gamdata_SO)
        cointext.SetDetail($" {gamdata_SO.Coinsaved.getvalue}");
    }

    private void BulletChanged()
    {
        if (player_so)
        {

        if(player_so.current_bulletcount!=null)  bulletText.SetDetail($"Bullets: {player_so.current_bulletcount.getvalue}");
        }
    }

 
    private void HandleHurt()
    {
        if (DamageHud)
        {
            DamageHud.gameObject.SetActive(true);
            DamageHud.alpha=1;


           if(healthfade!=null)
            StopAllCoroutines();
           healthfade=StartCoroutine(JfCorutine.LerpCanvas_Alpha(DamageHud,0,fadetime
           ,()=>DamageHud.gameObject.SetActive(false)));
        }
        
        barAnimator.AnimateTo(player_so.health.GetnormalizedValue,0.5f);
    }

   
    void UpdateHealth()
    {
        //healthslider.value=player_so.health.GetnormalizedValue; 
        healthslider.value=barAnimator.CurrentValue;
         healthtext.text=$"{player_so.health.getvalue}/{player_so.health.get_MaxValue}";

            if (player_so.health.isempty)
            {
              isover=true;   
           // Show_Information("You DIed");
            gamdata_SO.PauseGame();
            StaticUpdater.DelayedCall(() =>
            {
                
             if (gameoversys)
            {
                gameoversys.Open();
                gameoversys.Setup("10/0");
            }
            },
            3);
            //show GameOver
        }
    }


     private void HandleStateChange(GameDirector.GameSate sate)
    {
        switch (sate)
        {
            case GameDirector.GameSate.calm:
                break;
            case GameDirector.GameSate.excalation:
            FullwindowOpen.SetDetail("THe Spirits are Coming",1);
            FullwindowOpen.fadeout=true;
                break;
            case GameDirector.GameSate.climax:
           // Show_Information("more Spirits are Coming");
                break;
            case GameDirector.GameSate.boss:
            FullwindowOpen.SetDetail("THe Champion is coming");
                break;
        }
    }


    void OnDestroy()
    {
        OnPlayerHurt.UnRegister(HandleHurt);
        GameDirector.ins.OnStateChange-=HandleStateChange;

        gamdata_SO.OnBulletChange-=BulletChanged;
        gamdata_SO.OnCoinChange-=coinchange;
        barAnimator.OnValueChanged-=UpdateHealth;

    }
}
