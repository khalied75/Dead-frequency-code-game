using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Ui : MonoBehaviour
{
    [SerializeField]
    private Text text_Emess;
    [SerializeField]
    private Text bullet_text;
    [SerializeField]
    private GameObject DisActiveMenuGaem;
    [SerializeField]
     private int SetnumberOgbullet;
    [HideInInspector]
    public int numberOfbullet;
    public void interactmessage(string message) 
    {
        text_Emess.text = message.ToString();
    }
    private void Update()
    {
        bullet();
    }
    public void bullet()
    {
        
        bullet_text.text = numberOfbullet.ToString();
    }
    public void CallDisActiveMenuStart(GameObject gemDesactive) 
    {
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
       gemDesactive.SetActive(false); 
    }
    
    public void reload() 
    {
        numberOfbullet =SetnumberOgbullet;
    }
    public int setbullet(int bulletNumber)
    {

        this.numberOfbullet = bulletNumber;
        return numberOfbullet;
    }
    public void Levels(int Level)
    {
        SceneManager.LoadScene(Level);
    }
    public void exit() 
    {
        Application.Quit();
    }
    public void ReloadCurrentLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
