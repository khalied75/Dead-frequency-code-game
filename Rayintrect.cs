using UnityEngine;

public class Rayintrect : MonoBehaviour
{
    [SerializeField]
    private LayerMask Layermask;
    [SerializeField]
    private Ui ui;
    [SerializeField]
    private float disRay;
 
    private Camera cam;
    private void Start()
    {
        cam = Camera.main;
    }
    private void Update()
    {
        Ray hit=new Ray(cam.transform.position,cam.transform.forward);
        RaycastHit raycastHit;
        //Debug.DrawRay(hit.origin,hit.direction*disRay,Color.red);
        if (Physics.Raycast(hit,out raycastHit,disRay,Layermask))
        {
            if (raycastHit.collider.TryGetComponent<inrectable>(out inrectable Inrectable))
            {
                ui.interactmessage(Inrectable.promtMassge);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    Inrectable.getinrect();
                }
            }
           
        }
        else
        {
            ui.interactmessage(string.Empty);
        }
    }
    
}
