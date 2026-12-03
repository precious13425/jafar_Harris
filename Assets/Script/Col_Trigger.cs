using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Col_Trigger : MonoBehaviour
{
    public UnityEvent OnENterEvent,OnExitEvent;
    public LayerMask tagUser;
    void OnTriggerEnter(Collider other)
    {
      //if(transform.co)
        if(other.transform.CompareLayer(tagUser))
       OnENterEvent?.Invoke();
    }

     void OnTriggerExit(Collider other)
    {

        if(other.transform.CompareLayer(tagUser))
       OnExitEvent?.Invoke();
    }
}
