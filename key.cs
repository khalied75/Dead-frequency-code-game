using UnityEngine;
using UnityEngine.InputSystem;

public class key :inrectable
{
    [SerializeField]
    private door Door;
    [SerializeField]
    private GameObject gameText;

    private void Start()
    {
         
    }
    public override void getinrect() 
    {
        Door.GetDoorOpen(true);
        if (gameText !=null) 
        {
            gameText.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Time.timeScale = 0;

        }
        Destroy(gameObject);
    }
}
