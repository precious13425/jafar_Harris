using System;
using System.Collections;
using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public interface ImovePos
{
    void SetMovePosition(Vector3 position, float speed);
    void StopMove();
}

[RequireComponent (typeof(NavMeshAgent))]
public class navMover : MonoBehaviour, ImovePos
{
    public UnityEngine.AI.NavMeshAgent agent;
    Vector3 targ;
    float movespeed;
    //[serializa] unityev OnMoveStart,OnMoveEnd;
    public System.Action OnMoveChange;
    [SerializeField]UnityEvent OnmoveStart,OnMoveEnd;
public bool ismoving;
public bool userandommovement;

    public void SetMovePosition(Vector3 position, float speed)
    {
       if(!ismoving)
        OnmoveStart?.Invoke();

        targ = position;
        if (userandommovement)
        {
            Vector3 addrandom=UnityEngine.Random.insideUnitCircle*(agent.stoppingDistance-0.5f);
            targ=position+addrandom;
        }
        movespeed = speed;
        agent.enabled = true;
        ismoving=true;
        agent.enabled=true;
    }

    void Update()
    {
        if(!ismoving)
        return;

        if (transform.InRange(targ, 1))
        {
            StopMove();
        }
        else
        {
            agent.speed = movespeed;
            agent.destination = targ;

        OnMoveChange?.Invoke();
        }
    }

    public void StopMove() {
      if(ismoving)
        OnMoveEnd?.Invoke();
        OnMoveChange?.Invoke();
        agent.enabled=false;
        ismoving=false;
    }

    public void PauseMovement(float pauseval)
    {
        StopMove();
        StopAllCoroutines();
        StartCoroutine(RestartMovement(pauseval));
    }

    private IEnumerator RestartMovement(float stoptime)
    {
       yield return new WaitForSeconds(stoptime);
       SetMovePosition(transform.position,movespeed);
    }
}


public class Dir2PosCoverter : MonoBehaviour
{   
    [SerializeField]Transform roottansform;
    public ImovePos Mover;
   
     public void Convert2_Position(Vector3 Dir,float speed)
    {
        var newpos=roottansform.position+Dir.ZeroY().normalized;
        Mover.SetMovePosition(newpos,speed);
       
    }
}


public class Pos2DirCOnverter : MonoBehaviour
{   
    [SerializeField]Transform roottansform;
    public ImovePos Mover;
     public void Convert2_Dir(Vector3 position,float speed)
    {
        var newdir=roottansform.position-position;
        Mover.SetMovePosition(newdir.ZeroY().normalized,speed);
       
    }

    

}
   
