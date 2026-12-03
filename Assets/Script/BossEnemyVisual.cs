using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BossEnemyVisual : MonoBehaviour
{
  public static Action<value_changedstruct>OnValueChanged;
  public GameObject root_Transform;
  public Slider healthslider;
  public TMP_Text detailText;
  BarAnimator barAnimator=new BarAnimator();
  public Coroutine coroutine;

  private void Start() {
    OnValueChanged+=HandleChangeStrut;
       barAnimator.OnValueChanged+=HandleChange;
  }

    private void HandleChange()
    {
       healthslider.value=barAnimator.CurrentValue;
    }

    private void HandleChangeStrut(value_changedstruct changedstruct)
    {
        if (changedstruct.normalizedvalue<=0)
         {
           StopAllCoroutines();
         root_Transform.SetActive(false);
         return;
         //show GameOver
         }
        root_Transform.SetActive(true);


        // healthslider.value=energy.GetnormalizedValue; 
        barAnimator.AnimateTo(changedstruct.normalizedvalue,1);
         detailText.text=$"{changedstruct.enemyName} ({changedstruct.currentval}/{changedstruct.maxval})";

           



    }

    void OnDisable()
    {
    OnValueChanged-=HandleChangeStrut;
  

    }
}
