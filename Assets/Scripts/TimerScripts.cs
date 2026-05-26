using UnityEngine;
using UnityEngine.UI;

public class TimerScripts : MonoBehaviour
{
    public Image digit1;
    public Image digit2;
    public Image timeIsUp;
    public Sprite[] digits;
    public float timespeed = 1;
    
    public Animator timeAnim;

    public float timeRemaining = 60f;
    private int lastSecond = -1;
    
    void Update()
    {
        
        if (timeRemaining > 0.01f)
        {
            timeRemaining -= Time.deltaTime * timespeed;
            
            int currentSecond = Mathf.Max(0, Mathf.FloorToInt(timeRemaining));

            if (currentSecond != lastSecond)
            {
                TimerSprites(currentSecond);
                lastSecond = currentSecond;
            }
        }
        else
        {
            timeRemaining = 0;
            if (lastSecond != 0)
            {
                TimerSprites(0);
                lastSecond = 0;
            }

            if (timeAnim != null)
            {
               
                timeAnim.SetTrigger("TimeIsUp");
            }
        }
    }

    void TimerSprites(int seconds)
    {
        int dig1 = seconds / 10;
        int dig2 = seconds % 10;

        if (digits != null && dig1 < digits.Length && dig2 < digits.Length)
        {
            digit1.sprite = digits[dig1];
            digit2.sprite = digits[dig2];
        }
    }
}
