using UnityEngine;

public class PlayerInput : MonoBehaviour
{
    private Player actionMap;
    [HideInInspector]
    public Player.FoteActions move;

    private  playerMove playerMove;

    private LookingCamra looking;

    
    private void Awake()
    {
        
        playerMove = GetComponent<playerMove>();
        actionMap = new Player();
        move = actionMap.fote;
        looking = GetComponent<LookingCamra>();
        actionMap.fote.Jump.performed += ctx => playerMove.Jump();
        move.speedPlus.performed += ctx => playerMove.spring();
        move.Crouch.performed += ctx => playerMove.Crouch();
    }
    private void FixedUpdate()
    {
       
        playerMove.Move(move.Move.ReadValue<Vector2>());
        looking.MoveingCam(move.mouse.ReadValue<Vector2>());
    }
   
    private void OnEnable()
    {
       move.Enable();
    }

    private void OnDisable()
    {
        move.Disable();
    }

}