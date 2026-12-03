using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Player_SO", menuName = "playerData", order = 0)]

public class Player_SO : ScriptableObject
{
    #region  PlayerTransform World object
   
   [SerializeField]GameObject PlayerPrefab;
    Transform playerTransform;
    [SerializeField] float Bullet_count_start,health_base,gundamage_base=3,axedamage_base=1;
     [NonSerialized] float healthmodifier,gun_damageModifier,axedamage_modifier;
    [SerializeField] float staminastart=10;
    public float axe_StaminaCost=3;
    
    [NonSerialized]public Pooltype health;
    [NonSerialized]public Pooltype current_bulletcount;
    
    [SerializeField]Progression_data progression_Data;
   

    public float GetLevel()
    {
        if (progression_Data != null)
        {
            return progression_Data.Level;
        }
        return 10000000000;
    }

    public void NewPlayer(Transform mytransform)
    {
        playerTransform=mytransform;
        current_bulletcount=new Pooltype(Bullet_count_start);
        health=new Pooltype(GetNewHealth(),true);
    }

    public Transform GetPlayer=>playerTransform;

    internal Transform SpawnPlayer(Vector3 position)
    {
        if (!PlayerPrefab)
        {
            Debug.LogWarning("Missing player");
            return null;
        }
        
       var player_T=GameObject.Instantiate(PlayerPrefab).transform;
       player_T.position=position;
       return player_T;
    }

    internal float getGunDamage() => gundamage_base + gun_damageModifier;

    internal float GetNewHealth() => health_base + healthmodifier;
    internal float getAxeDamage() => axedamage_base + axedamage_modifier;

    public void Modifie_Health(float baseval) => healthmodifier += baseval;


    public void Modifie_GunDamage(float baseval) => gun_damageModifier += baseval;


    public void Modifie_axeDamage(float baseval) => axedamage_modifier += baseval;


    public float getStamina()
    {
        return staminastart+(GetLevel()*3);
    }
    #endregion

}
