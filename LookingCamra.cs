using Unity.Mathematics;
using UnityEngine;

public class LookingCamra : MonoBehaviour
{

    [SerializeField]
    private float speed;

    private float Xrotation, Yrotation;
    private Camera camera;
    private Vector3 Yaxis, Xaxis;
    private void Start()
    {
        camera = Camera.main;
        if (camera==null)
        {
            Debug.LogError("the Main Camra not find>>>>>");
 
        }
    }
    public void MoveingCam(Vector2 input) 
    {
        Yaxis.y = input.y;
        Xaxis.x = input.x;
        Xrotation -= (Yaxis.y* Time.deltaTime) * speed;
        camera.transform.localRotation = Quaternion.Euler(Xrotation,0,0);
        Xrotation = Mathf.Clamp(Xrotation,-80f,80f);
        //move y axis
        Yrotation = (Xaxis.x * Time.deltaTime) * speed;
       transform.localEulerAngles += new Vector3(0, Yrotation, 0);


    }
}
