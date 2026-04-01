using UnityEngine;
using System.Collections;

public class Health : MonoBehaviour
{
    [Header("Health")]
    [SerializeField] private float startingHealth;
    public float currentHealth { get; private set; }

    [Header("iFrames")]
    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;

    [Header("Components")]
    [SerializeField] private Behaviour[] components;

    [Header("Sounds")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private AudioClip hurtSound;


    private WaitForSeconds flashWait;

    private Animator anim;
    private SpriteRenderer spriteRend;
    private bool dead;
    private bool invulnerable;


    private static readonly Color HurtColor = new Color(1, 0, 0, 0.5f);
    private static readonly Color NormalColor = Color.white;

    private void Awake()
    {
        currentHealth = startingHealth;
        anim = GetComponent<Animator>();
        spriteRend = GetComponent<SpriteRenderer>();
        flashWait = new WaitForSeconds(iFramesDuration / (numberOfFlashes * 2));
    }

    public void TakeDamage(float _damage)
    {
        if (invulnerable) return;
        currentHealth = Mathf.Clamp(currentHealth - _damage, 0, startingHealth);

        if (currentHealth > 0)
        {
            anim.SetTrigger("hurt");
            StartCoroutine(Invunerability());
            SoundManager.instance?.PlaySound(hurtSound);
        }
        else if (!dead)
        {
            Die();
        }
    }

    private void Die()
    {
        dead = true;
        SetComponents(false);
        anim.SetBool("grounded", true);
        anim.SetTrigger("die");
        SoundManager.instance?.PlaySound(deathSound);
    }

    public void AddHealth(float _value)
    {
        currentHealth = Mathf.Clamp(currentHealth + _value, 0, startingHealth);
    }

    private void SetComponents(bool state)
    {
        foreach (Behaviour component in components)
            if (component != null)
                component.enabled = state;
    }

    private IEnumerator Invunerability()
    {
        invulnerable = true;
        Physics2D.IgnoreLayerCollision(10, 11, true);

        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = HurtColor;
            yield return flashWait;
            spriteRend.color = NormalColor;
            yield return flashWait;
        }

        Physics2D.IgnoreLayerCollision(10, 11, false);
        invulnerable = false;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }

    public void Respawn()
    {
        dead = false;
        AddHealth(startingHealth);
        anim.ResetTrigger("die");
        anim.Play("idle");
        StartCoroutine(Invunerability());
        SetComponents(true);
    }
}