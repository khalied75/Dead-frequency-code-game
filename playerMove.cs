using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class playerMove : MonoBehaviour
{
    //audio
    [SerializeField]
    private GameObject clipFeet;
    [SerializeField]
    private basicGun Gun;
    [SerializeField]
    private Animator anim_gun;
    [SerializeField]
    private float gravity;
    [SerializeField]
    private float speed;
    [SerializeField]
    private Vector3 postionEndGame;



    [Header("control")]
    [SerializeField]
    private float height;
    private Vector3 Ygravity;
    private bool isGronded;
    private CharacterController characterController;
    public void DeiedPlayer() 
    {
        
        Destroy(this);
        Destroy(anim_gun);
        Destroy(Gun.GetComponent<basicGun>());      
          
    }
   
    private bool plausSpeed=false;

    private Animator animatorPlayer;


      // crouch
    private float Crouching;
    private bool Crouc_lock;
    private bool Lockcursot = false;
    private bool lerpCrouch;
    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        animatorPlayer = GetComponent<Animator>();
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0;
    }
    private void cursor() 
    {
        //show & hide the cutsor
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }
        else if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
        }
    }
    private void Update()
    {
        if (Lockcursot)
        {
            cursor();
        }
        else if (Time.timeScale==1)  
        {
            Lockcursot = true;
        }
        isGronded = characterController.isGrounded;
        Debug.Log(isGronded);
        if (lerpCrouch == true) 
        {
            Crouching += Time.deltaTime;
            float p = Crouching / 1;
            p*= p;
            if (Crouc_lock == true)
            {

                characterController.height = Mathf.Lerp(characterController.height, 1, p);
            }
            else 
            {
                characterController.height = Mathf.Lerp(characterController.height, 2, p);
            }
            if (Crouching > 0.99f) 
            {
                lerpCrouch = false;
                Crouching = 0f;
            }
        }
    }
    
   
    public void Move(Vector2 input) 
    {
        Vector3 axisMove = Vector3.zero;
        axisMove.x = input.x;
        axisMove.z = input.y;
        characterController.Move(transform.TransformDirection(axisMove)*speed*Time.deltaTime);
        if (math.abs(axisMove.x) > 0.1f || math.abs(axisMove.z) > 0.1f)
        {
            clipFeet.SetActive(true);
            animatorPlayer.SetBool("walk", true);

        }
        else 
        {
            clipFeet.SetActive(false);
            animatorPlayer.SetBool("walk", false);

        }
        if (Ygravity.y<0.1 && isGronded) 
        {
            Ygravity.y = -2f;
        }
        Ygravity.y -= gravity;
        characterController.Move(Ygravity  * Time.deltaTime);
        
           
      
    }
    public void EndofGame() 
    {
        transform.position = postionEndGame;
        Debug.Log("done");
    }
    public void Jump() 
    {
        if (isGronded) 
        {
        Ygravity.y= math.sqrt(height*-3f*-gravity);
        }
    }
    public void spring() 
    {
        plausSpeed = !plausSpeed;
        if (plausSpeed)
        {
            speed = 5 + speed;
        }
        else 
        {
            speed = speed - 5;
        }
    }
    public void Crouch() 
    {
        Crouc_lock = !Crouc_lock;
        Crouching = 0;
        lerpCrouch = true;
    }
   
}
