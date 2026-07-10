using UnityEngine;

public class Attack : MonoBehaviour
{
    

    private healithBar HealithBar;

    private void Start()
    {
    
        HealithBar = GameObject.Find("healithBAr").transform.GetChild(0).GetComponent<healithBar>();
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            HealithBar.DamgeAttack();


        }
    }
  
}
