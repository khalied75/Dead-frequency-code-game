using UnityEngine;

public class GunROtate1 : MonoBehaviour
{
    [SerializeField]
    public Transform target;

    private bool lockGunRotata=true;

    [SerializeField]
    private int speed;
 
    private void Update()
    {
        if (lockGunRotata) 
        {
            Implement();
        }
    }

    private void Implement() 
    {
        Vector3 TargetPOsrion = target.position;
      
        transform.position = Vector3.Lerp(transform.position,TargetPOsrion,speed);
        transform.rotation= Quaternion.Lerp(transform.rotation,target.rotation,speed);
    }
}
