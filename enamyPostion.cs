using System.Collections;
using UnityEngine;

public class enamyPostion : MonoBehaviour
{
    [SerializeField]
    private GameObject []EnmaysArrys=new GameObject[2];

    [Header("the value")]
    [SerializeField]
    [Range(0,100)]
    private int  maxEnmayinstishte,StartTime,reTimeEnmay;


 
    private void Start()
    {
        StartCoroutine(enm(maxEnmayinstishte));
    }

    private IEnumerator enm(int MaxEnmayinstishte) 
    {
        yield return new WaitForSeconds(StartTime);
        for (int i=1;i<maxEnmayinstishte; i++) 
        {
            float progress = (float)i / MaxEnmayinstishte;
            float AdustedTime = reTimeEnmay;
            if (progress >= 0.75f)
            {
                AdustedTime /= 4;
            }
            else if (progress >= 0.5f)
            {
                AdustedTime /= 3;
            }
            else if(progress>=0.25f)
            {
                AdustedTime /= 2;
            }



                int randomEnamy = Random.Range(0, EnmaysArrys.Length);
            GameObject gemEnmay = Instantiate(EnmaysArrys[randomEnamy],transform.position,Quaternion.identity);
            gemEnmay.transform.SetParent(transform);


          
            yield return new WaitForSeconds(AdustedTime);
        }

    }

}
