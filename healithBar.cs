using System;
using UnityEngine;
using UnityEngine.UI;

public class healithBar : MonoBehaviour
{
    private Scrollbar HealithBar;
    private playerMove PlayerMove;

    private float currentHealth, Maxhealth = 8;
    public void  DamgeAttack() 
    {
        currentHealth--;
       
        getBarHealith(Maxhealth,currentHealth);
    }
        
    [SerializeField]
    private GameObject deidUi;
    private void Start()
    {
        currentHealth =Maxhealth;
        PlayerMove = GameObject.FindWithTag("Player").GetComponent<playerMove>();
        HealithBar = GetComponent<Scrollbar>();
        
    }
    public  void  getBarHealith(float maxHealith,float currentHealith) 
    {
        if (currentHealith > 0)
        {
            HealithBar.size = currentHealith / maxHealith;
        }
        else 
        {
            deidUi.SetActive(true);
            
            PlayerMove.DeiedPlayer();

            Cursor.lockState = CursorLockMode.None;
        }
    }
}
