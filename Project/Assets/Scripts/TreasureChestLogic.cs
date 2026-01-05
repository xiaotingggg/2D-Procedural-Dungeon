using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class TreasureChestLogic : MonoBehaviour
{
    public enum TreasureType { PowerBoost, BulletSpeedBoost }
    public TreasureType treasureType = TreasureType.PowerBoost;

    
    private bool playerInRange = false;
    private HeroStats heroStats;    // To check Coins, SilverKeys, Power
    private HeroShoot heroShoot;   // To update BulletSpeed
    private TopDownController heroMovement;

    void Update()
    {
        if(!playerInRange || heroStats == null) return;

        // Buy PowerBoost
        if (Input.GetKeyDown(KeyCode.P)) 
        {
            
            if (heroStats.Coins >= 10)
            {
                heroStats.Coins -= 10;
                heroStats.Power += 1;
                SFXManager.Instance.PlaySFX(SFXManager.Instance.coinCollect);
                //Debug.Log("Power Boost Purchased!");
            }
        }

        // Buy BulletSpeedBoost
        if (Input.GetKeyDown(KeyCode.B)) 
        {
            
            if (heroStats.SilverKeys >= 8)
            {
                if (heroShoot != null)
                {
                    heroStats.SilverKeys -= 8;
                    //Debug.Log($"BulletSpeed before: {heroShoot.BulletSpeed}");
                    heroShoot.BulletSpeed += 4.0f;
                    SFXManager.Instance.PlaySFX(SFXManager.Instance.coinCollect);
                    //Debug.Log($"BulletSpeed after: {heroShoot.BulletSpeed}");
                    //Debug.Log("Bullet Speed Boost Purchased!");
                }
            }
        }

        // Buy Hero Movement Speed Boost
        if (Input.GetKeyDown(KeyCode.M)) 
        {
            
            if (heroStats.Coins >= 5)
            {
                if (heroMovement != null)
                {
                    heroStats.Coins -= 5;
                    heroMovement.Speed += 2f;
                    SFXManager.Instance.PlaySFX(SFXManager.Instance.coinCollect);
                    Debug.Log("Movement Speed Boost Purchased! New speed: " + heroMovement.Speed);
                }
                /*else
                {
                    Debug.LogWarning("TopDownController (movement) component missing on player.");
                }*/
            }   
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
      
        HeroStats hs = collision.GetComponent<HeroStats>();
        if (hs != null)
        {
            playerInRange = true;
            heroStats = hs;
            heroShoot = hs.GetComponent<HeroShoot>();
            heroMovement = hs.GetComponent<TopDownController>();
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        HeroStats hs = collision.GetComponent<HeroStats>();
        if (hs != null && hs == heroStats)
        {
            playerInRange = false;
            heroStats = null;
            heroShoot = null;
            heroMovement = null;
            //Debug.Log("Player left chest range.");
        }
    }
}