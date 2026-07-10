using UnityEngine;

public class knife : MonoBehaviour
{
    [SerializeField]
    private AudioClip []audioknifeAir;
    private AudioSource audioSource;
    private Animator animator;
    private bool damgeBoolSound=true;
    [HideInInspector]
    public bool knifeBool=true;
    [SerializeField]
    private GameObject bloodaffect;
    [SerializeField]
    private GameObject[] bloodObject;
    [SerializeField]
    private AudioClip[] audioOfdamge;
    
    private void Start()
    {
        
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();
        Debug.Log("done");

    }
    private void Update()
    {

        if (Input.GetMouseButtonDown(0) && knifeBool) 
        {
            strikeKnife();
            shot();    
        }
         

    }
    private void shot() 
    {
        Ray ray = new Ray(Camera.main.transform.position,Camera.main.transform.forward);
        RaycastHit hitinfo;
        Debug.DrawLine(ray.origin,ray.direction * 2f,Color.red);
        if (Physics.Raycast(ray, out hitinfo,2.5f))
        {
            if (hitinfo.collider.CompareTag("enamy"))
            {
                damgeBoolSound = false;
                int randomcloof = Random.Range(0, bloodObject.Length);
                Debug.Log("done");
                bloodaffect.SetActive(true);
                if (!damgeBoolSound) 
                {
                    int randomKnife = Random.Range(0, audioknifeAir.Length);
                    float randomPitch = Random.Range(0.65f, 0.8f);
                    audioSource.pitch = randomPitch;
                    int randomOfdamge = Random.Range(0,audioOfdamge.Length);
                    audioSource.PlayOneShot(audioOfdamge[randomOfdamge]);
                }
                hitinfo.collider.GetComponent<enamy>().getHealithEamy(1);
                Instantiate(bloodObject[randomcloof],hitinfo.point,Quaternion.LookRotation(hitinfo.normal));
                damgeBoolSound = true;
            }
        }
    }
    private void strikeKnife() 
    {
        if (damgeBoolSound) 
        {
        int randomKnife = Random.Range(0, audioknifeAir.Length);
       float randomPitch = Random.Range(0.65f, 0.8f);
        audioSource.pitch = randomPitch;
        audioSource.PlayOneShot(audioknifeAir[randomKnife]);
        }
        animator.SetTrigger("strike");
    }
    

     
}
