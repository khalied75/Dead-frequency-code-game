using UnityEngine;

public class HoldsThegun :inrectable
{
    //[SerializeField]
    private Animator animator_player;

    private Camera cam;
    [SerializeField]
    private Transform GunParent;

    [SerializeField]
    private Vector3 camaraPostion;
    [SerializeField]
    private GameObject Gun;

    [SerializeField]
    private GameObject tr_rig_gun;


    [SerializeField]
    private Ui ui_text_bullet;
    private void Start()
    {
        
        cam = Camera.main;
        animator_player = GameObject.Find("Man_03").GetComponent<Animator>();
  
        
    }
    public override void getinrect()
    {
        animator_player.SetBool("holdGun", true);
        tr_rig_gun.SetActive(true);
        ui_text_bullet.setbullet(30);
        //cam.transform.localPosition = camaraPostion;
        Gun.SetActive(true);
        Destroy(GunParent.gameObject);
    }
}
