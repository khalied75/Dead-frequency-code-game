using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;

public class enamy : MonoBehaviour
{
    //healih player
    [SerializeField]
    private int healithEnamy;
    public void getHealithEamy(int HealthEnamy)
    {
        this.healithEnamy -= HealthEnamy;
        
    }
     
 
    private playerMove GetPlayerMove;

    private float distance;
    private Transform player;
    private NavMeshAgent agentAi;
    private Animator animator;
    private audioiEnamy AudioiEnamy;
    private settingEnmay SettingEnmay;
    private bool BoolEnmayDead=true;
    // static
    public static enamy Enmay;
    private void Start()
    {
        player = GameObject.FindWithTag("Player").GetComponent<Transform>();
        agentAi = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        Enmay = this;
        SettingEnmay = GameObject.Find("NumberOfEnmay").GetComponent<settingEnmay>();
        GetPlayerMove = GameObject.FindWithTag("Player").GetComponent<playerMove>();
        AudioiEnamy = GetComponent<audioiEnamy>();
    }
    void Update()
    {
        if (true)
            function();
     

    }
    private void function()
    {
        distance = Vector3.Distance(transform.position, player.transform.position);

        //Debug.Log(distance);
        if (distance > 1.5f)
        {
            if (healithEnamy > 0)
            {
                animator.SetBool("move", true);
                animator.SetBool("attack", false);
                agentAi.destination = player.position;
            }

        }
        else
        {
            if (healithEnamy > 0)
            {
                agentAi.destination = player.position;
                animator.SetBool("move", false);
                animator.SetBool("attack", true);
            }
        }
        //health enamy condition 
        if (healithEnamy<=0) 
        {
            if (BoolEnmayDead) 
            {
            SettingEnmay.MinsNumberOfEnmay();
                BoolEnmayDead = false;
            }
            AudioiEnamy.getsoundOff();
            Debug.Log("enamy Dead");
            animator.SetBool("death",true);

        }
       
    }
 
}
