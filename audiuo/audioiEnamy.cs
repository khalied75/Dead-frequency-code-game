
using System.Collections.Generic;
using UnityEngine;

public class audioiEnamy : MonoBehaviour
{
    private AudioSource audioSource;
    float randomPitch;

    [SerializeField]
    private GameObject audioDEahtEnamy;
    
    private Transform target;

    [SerializeField]
    private float maxDistance;

    private bool soundOff = true;


    [SerializeField]
    private AudioClip  []soundChase =new AudioClip[3];
    [SerializeField]
    private AudioClip audioDeath;
    public bool getsoundOff()
    {
        audioSource.Stop();
        soundOff = false;
        return soundOff;
    }

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        randomPitch = Random.Range(0.65f,0.8f);
        audioSource.pitch = randomPitch;
        target = GameObject.FindWithTag("Player").GetComponent<Transform>();
        audioSource.clip = soundChase[Random.Range(0, soundChase.Length)];
    }
    private void Update()
    {
        sound();
         
    }
    private void sound()
    {
        
        float distance = Vector3.Distance(target.position,transform.position);
        float voulme =Mathf.Abs(0.6f - (distance / maxDistance));
        if (distance < maxDistance && soundOff)
        {
            ; ; ; ; ; ; ; ; ; ; ; ; ; ; ; ;

            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }
            

            audioSource.volume =  (voulme);
        }
        else if(soundOff)
        {
            if (soundOff)
            {
                if (audioSource.isPlaying)
                {
                    audioSource.Stop();
                }
            }
           
        }
        if (!soundOff && distance < maxDistance )
        {
            audioDEahtEnamy.SetActive(true);
            Destroy(gameObject, 4);       
        }

    }
   
}
