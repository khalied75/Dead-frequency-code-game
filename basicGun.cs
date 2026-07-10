//using Unity.Mathematics;
using UnityEngine;

public class basicGun : MonoBehaviour
{

    [HideInInspector]
    public int numberOfBulletKnife=15; 

    private Animator animator;
    [SerializeField]
    private Ui ui;

    [SerializeField]
    private PlayerInput input;


    [SerializeField]
    private AudioClip shotsound;

    [SerializeField]
    private AudioClip emmptybullet;

    [SerializeField]
    private AudioClip audioReload;
    public static basicGun BasicGun;

    private AudioSource audioSource;

    [SerializeField]
    private GameObject bullet,postionOfbullet;

    [SerializeField]
    private LayerMask enamyLayer;


    public bool checkgun=true;
    public bool checkGunreload=true;
    public bool Instantiatebullet= true;

    [SerializeField]
    private GameObject[] bloodObject;
    [SerializeField]
    private bool gunReloadBool;

    private void Start()
    {
        BasicGun = this;
        animator = GetComponent<Animator>();
        audioSource = GetComponent<AudioSource>();
        input.move.shot.performed += ctx =>shotend();
        input.move.reload.performed += ctx =>checkreload();
        reload(); 
    }
    private void Update()
    {
    }

    private void shotend() 
    {
        if (checkgun) 
        {
            shot();
        }
    }
    private void shot()
    {
        Vector3 centerScreen = new Vector3(0.5f,0.5f,0);
        Ray ray = Camera.main.ViewportPointToRay(centerScreen);
        RaycastHit hitInfo;
        if (ui.numberOfbullet > 0)
        {
            animator.SetTrigger("shotTrigger");
          
            if (Physics.Raycast(ray,out hitInfo,Mathf.Infinity,enamyLayer))
            {
                if (hitInfo.collider.TryGetComponent<enamy>(out enamy Enamy))
                {
                    Enamy.getHealithEamy(1);
                    Debug.Log("enamy demage");
                    //blood Affect 
                    int random = Random.Range(0, bloodObject.Length);
                    GameObject destrory= Instantiate(bloodObject[random],hitInfo.point,Quaternion.LookRotation(hitInfo.normal));
                   
                    
                }
            }
            if (Instantiatebullet) 
            {
            GameObject geninsti = Instantiate(bullet); 
            geninsti.transform.SetParent(postionOfbullet.transform);
            geninsti.transform.localPosition = postionOfbullet.transform.localPosition;
            }
            numberOfBulletKnife--;
        }
        else 
        {
            audioSource.PlayOneShot(emmptybullet);
        }
    }
    public void gunShot() 
    {
        if (ui.numberOfbullet>0) 
        {
        ui.numberOfbullet--;
        }

    }
    public void soundShot() 
    {
        audioSource.PlayOneShot(shotsound);

    }
    private void checkreload()
    {
        Debug.Log(checkGunreload);
        if (checkGunreload && gunReloadBool)
        {
            reload();
        }
    }
    private void reload() 
    {
        if (ui.numberOfbullet<=29) 
        {
        animator.SetTrigger("reloadTrigger");
            audioSource.PlayOneShot(audioReload);
        }
    }
   
}
