using UnityEngine;

public class bulletOut : MonoBehaviour
{
    private Rigidbody rb;
    private Vector3 force;


    [Range(1, 10)]
    [SerializeField]
    private int min;

    [Range(1, 20)]
    [SerializeField]
    private int max;
    private void Start()
    {
        rb = GetComponent<Rigidbody>();

    }
    private void Update()
    {
        float floatForce = Random.Range(min,max);
        force = new Vector3(floatForce, floatForce, 0);
        force.x *= -1;
        rb.AddForce(force,ForceMode.Impulse);
    }
    private void OnTriggerEnter(Collider other)
    {
        Destroy(gameObject);
    }
}
