using System;
using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class GameDirector:Jf_Singleton<GameDirector>{
   
    #region  gamestate
    public GameSate gameSate;
    public bool isactive=true; 

   
   public Player_SO player_SO;
   public Gamdata_SO gamdata_SO;
   public GameEvent RestartGame;

    [SerializeField]bool autostart;



    public enum  GameSate
    {
        calm,excalation,climax,boss,finished
    }

   [SerializeField]Jf_Utils.Jf_timer timer;

    public UnityEvent Calm,Excalating,Climax,End,GameFinished,OnNewRun;
    public event Action onGameFinished;

    [SerializeField]DialoguePanel taskUi;

    #endregion

    public float maxkillcount;
    float counter;

    public void SetKillCount(float val)
    {
        maxkillcount=val;
        UpdateUI();
    }


    void Start()
    {
       if(autostart)
        NewRun();
        _EnemyManager.OnEnemyKilled+=HandleTask;

        if(RestartGame)
        RestartGame.Register(Restart);

        counter=0;
    }

    private void HandleTask(int obj)
    {
        counter++;
        if (counter >= maxkillcount)
        {
            counter=0;
            CallNextState();
        }
        UpdateUI();
    }

    private void CallNextState()
    {
        var nextstate=gameSate;

       switch (gameSate)
        {
            case GameSate.calm:
               nextstate=GameSate.excalation;
               Excalating?.Invoke();
            break;

            case GameSate.excalation:
               nextstate=GameSate.climax;
               Climax?.Invoke();
            break;

             case GameSate.climax:
               nextstate=GameSate.boss;
               End?.Invoke();
            break;

            case GameSate.boss:
            nextstate=GameSate.finished;
            KilledBossEnemy();
            break;
        }
        gameSate=nextstate;
        OnStateChange?.Invoke(gameSate);
    }


    public System.Action<GameSate>OnStateChange;

    
    private void UpdateUI()
    {
       taskUi.SetDetail($"{counter}/{maxkillcount}");
    }

 
    void Update()
    {
        if(!isactive)
        return;
        
        switch (gameSate)
        {
            case GameSate.calm:
                if (timer.UpdateTimer_bool(Time.deltaTime))
                {
                   CallNextState();
                   
                   
                }
            break;
            
        }
    }

    internal void KilledBossEnemy()
    {
     Invoke(nameof(CallEndGame),1);
    }

    internal void CallEndGame()
    {
       GameFinished?.Invoke();
       onGameFinished?.Invoke();
    }

public float startwaittime=4;
    public void NewRun()
    {
        Calm?.Invoke();
        gameSate=GameSate.calm;
        Gamdata_SO.isaggro=true;
        timer=new Jf_Utils.Jf_timer(startwaittime);
        OnNewRun?.Invoke(); 
        isactive=true;

    }


  



    public void Restart()
    {
        LevelLoad_System.FadeInScene(SceneManager.GetActiveScene().buildIndex);
    }


     public void QuitGame()
    {
        LevelLoad_System.FadeInScene(0);
    }




    void OnDestroy()
    {
        _EnemyManager.OnEnemyKilled-=HandleTask;

    }

}