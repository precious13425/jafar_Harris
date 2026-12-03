using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleTrigger : MonoBehaviour
{
    ParticleSystem myparticle;
    public float Delaytime=1;
    void Awake()
    {
        myparticle=GetComponent<ParticleSystem>();
        if (myparticle)
        {
            myparticle.Stop();
        }
        StopVFX();
    }


    public void StartVFX(){
        if (!myparticle)
        {
            myparticle=GetComponent<ParticleSystem>(); 
        }
        
        StopVFX();
        myparticle.gameObject.SetActive(true);
        myparticle?.Play();
    }

     public void StartVFX(float timer){
        if (!myparticle)
        {
            myparticle=GetComponent<ParticleSystem>(); 
        }
        
        StopVFX();
        myparticle.gameObject.SetActive(true);
        myparticle?.Play();
        Invoke("StopVFX",timer);
    }


    public void StopVFX()=>myparticle?.gameObject.SetActive(false);
}

