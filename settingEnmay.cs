using UnityEngine;
using UnityEngine.SceneManagement;

public class settingEnmay : MonoBehaviour
{
    [SerializeField]
    private int NumberOfenamy;

    private playerMove Player;


    private bool boolEnmay=true;

    [SerializeField]
    private int livelsOfGame;

    private void Start()
    {
        Player = GameObject.FindWithTag("Player").GetComponent<playerMove>();
    }
    public void MinsNumberOfEnmay() 
    {
        NumberOfenamy--;
        Debug.Log("player end");
    }
    private void Update()
    {
        if (NumberOfenamy<=0 && boolEnmay) 
        {
            SceneManager.LoadScene(livelsOfGame);
        }

    }
}
