using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KidScript : MonoBehaviour
{
    Animator kidAnim;
    public ParticleSystem punchEffect;
    float hitCount = 3f;
    float nextPunchTime;
    Rigidbody2D kidRb;
    public AudioClip hitClip;
    AudioSource audio;
    public Slider health;
    public Transform targetPosition;
    public Transform punkPos;
    public UIScripts ui;
    public PunkScript punk;
    float maxHealth = 100f;
    float currentHealth;
    public float amount = 30f;
    public bool isDead = false;

    public float stopDistance = 0.5f; 
    public float speed = 3f;
    bool iUsed = false;
    void Start()
    {
        currentHealth = maxHealth;
        health.maxValue = maxHealth;
        health.value = currentHealth;
        health.gameObject.SetActive(false);
        kidAnim = GetComponent<Animator>();
        kidRb = GetComponent<Rigidbody2D>();
        audio = GetComponent<AudioSource>();
        gameObject.SetActive(false);

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isDead) return;
        MoveOnScene();
    }
    private void Update()
    {
        if (isDead) return;
        PunchKid();
    }
    public void HealthKid(ref float currentHealth, float maxHealth, float ammount)
    {

        if (currentHealth <= 0 && ammount < 0) return;
        currentHealth += ammount;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        health.value = currentHealth;
    }
    private void OnTriggerStay2D(Collider2D other  )
    {
        if (isDead) return;
        if (other.CompareTag("HitPunch") && !iUsed)
        {
            iUsed = true;
            HealthKid(ref currentHealth, 100f, -30f);
            ui.UpdateScore(10);
            audio.PlayOneShot(hitClip);
            kidAnim.SetBool("HitKid",true);

            if (currentHealth <= 0f)
            {
                isDead = true;
                kidAnim.SetBool("HitKid", false);
                kidAnim.SetBool("IsGo", false);
                kidAnim.SetBool("IsIdle", false);
                kidAnim.SetBool("DeathKid",true);

                kidRb.simulated = false;
                this.enabled = false;
                health.gameObject.SetActive(false);
                return;
            }
            else
            {
                
                kidAnim.SetBool("HitKid",true);
                if (punchEffect != null) punchEffect.Play();
                Invoke("ResetHit", 0.5f);
            }
            
        }
    }
    void MoveOnScene()
    {
        if (targetPosition == null) return;

        float distance = Vector2.Distance(kidRb.position, targetPosition.position);

        if (distance > stopDistance)
        {
            Vector2 direction = ((Vector2)targetPosition.position - kidRb.position).normalized;

            Vector2 newPos = kidRb.position + direction * speed * Time.fixedDeltaTime;

            kidRb.MovePosition(newPos);
            
            
        }

        if (distance <= stopDistance)
        {
            kidAnim.SetBool("IsIdle", true);
            kidAnim.SetBool("IsGo", false);
            health.gameObject.SetActive(true);
        }
        else
        {
            kidAnim.SetBool("IsIdle", false);
            kidAnim.SetBool("IsGo", true);
        }

    }

    void PunchKid()
    {

        float dist = Vector3.Distance(punkPos.position, transform.position);

        if (dist < 1f && Time.time > nextPunchTime)
        {
            
            kidAnim.SetTrigger("PunchKid");
            nextPunchTime = Time.time + 1.5f;
        }
    }
    void ResetHit()
    {
        iUsed = false;
        kidAnim.SetBool("HitKid", false);
    }
}
