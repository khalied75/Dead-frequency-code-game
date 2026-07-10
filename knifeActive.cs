using UnityEngine;

public class knifeActive : MonoBehaviour
{

    [SerializeField]
    private Animator animatorPlayer;
    [SerializeField]
    private GameObject gun, knife;
    [SerializeField]
    private basicGun BasicGun;
    [SerializeField]
    private Transform Lhand, Rhand;

    [SerializeField]
    private GunROtate1 targetLhand, targetRhand;
    private void Start()
    {
        animatorPlayer = GameObject.FindWithTag("Player").GetComponent<Animator>();
    }
    private void Update()
    {
        if (BasicGun.numberOfBulletKnife<=0) 
        {
            targetLhand.target = Lhand;
            targetRhand.target = Rhand;
            gun.SetActive(false);
            knife.SetActive(true);
            animatorPlayer.SetTrigger("knife");
        }
    }
}
