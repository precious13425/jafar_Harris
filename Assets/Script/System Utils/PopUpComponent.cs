using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using TMPro;
using UnityEngine;

public class PopUpComponent : MonoBehaviour
{
    //this handles the popup spawned object ,
    //this is for damage popup

    public float scaleDuration=1;
   [SerializeField] Rigidbody rbody;
   public float startjumpval=3;
   public TMP_Text tMP_Text;
   Vector3 oroginalscale;
    void Awake()
    {
        oroginalscale=transform.lossyScale;
    }
    [SerializeField]bool active;
    float timer=0;
    // Start is called before the first frame update
    void OnEnable()
    {
        rbody.velocity=Vector3.up*startjumpval;
        active=true;
        transform.localScale=Vector3.one;
    }

    void Update()
    {
        if(!active)
        return;
        if (timer >= scaleDuration)
        {
            timer=0;
            DIsableObj();
            active=false;
            rbody.velocity=Vector3.zero;
            return;

        }
        timer+=Time.deltaTime;
        
        transform.localScale=Vector3.Lerp(transform.localScale,Vector3.zero,scaleDuration);

    }
    private void DIsableObj()
    {
        gameObject.SetActive(false);
    }

    public virtual void Setup(string dd)
    {
        if (tMP_Text)
        {
            tMP_Text.text=$"{dd}";
        }
        transform.localScale=Vector3.one;
        gameObject.SetActive(true);
    }

    public static PopUpComponent spawnPopup(Transform gm)
    {
       var spawnedprefab= gm.SpawnAt(Vector3.zero);
       PopUpComponent retval=spawnedprefab.GetComponent<PopUpComponent>();

       return retval;

    }
}
