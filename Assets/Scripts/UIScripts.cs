using UnityEditor.Build;
using UnityEngine;
using UnityEngine.UI;

public class UIScripts : MonoBehaviour
{
    public Canvas canvas;
    public Image healthFill;
    public GameObject healthbar;
    public GameObject health;
    public GameObject scoreS;
    public Image gameOver;
    public Image digit1;
    public Image digit2;
    public Image digit3;
    public Image win;
    public SpawnerScript spawner;
    public PunkScript punk;    
    public Sprite[] digitsScore;
    public TimerScripts timer;
    public float timeSpeed = 0;
    private float totalScore = 0f;
    
    Animator gameAnim;
    public static UIScripts instance;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        canvas.enabled = false; 
    }
    public void DamageHealth(float currentHealth,float maxHealth)
    {
        gameAnim = GetComponentInChildren<Animator>();
        healthFill.fillAmount = currentHealth / maxHealth;

        if (currentHealth <= 0f)
        {
            gameAnim.SetTrigger("GameOver");
            timer.timespeed = 0;
        }
    }

    public void UpdateScore(float currentScore)
    {
        totalScore += currentScore;
        int score = (int)totalScore;
        int tempScore = score;

        digit3.sprite = digitsScore[tempScore % 10];
        tempScore /= 10;

        digit2.sprite = digitsScore[tempScore % 10];
        tempScore /= 10;

     
        digit1.sprite = digitsScore[tempScore % 10];

        if (totalScore >= 100)
        {
            
            punk.animPunk.SetBool("Dance",true);
            win.GetComponent<Animator>().SetTrigger("Win");
            timer.timespeed = 0;
            spawner.CancelInvoke();

            healthFill.gameObject.SetActive(false);
            digit1.gameObject.SetActive(false);
            digit2.gameObject.SetActive(false);
            digit3.gameObject.SetActive(false);
            health.SetActive(false);
            healthbar.SetActive(false);
            scoreS.SetActive(false);
        }
    }
}
