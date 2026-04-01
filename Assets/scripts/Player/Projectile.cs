using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private float lifetime = 5f; // Made serializable so can tweak it in Inspector
    [SerializeField] private float damage = 1f;   // Made serializable so can tweak it in Inspector

    private float direction;
    private float currentLifetime;
    private bool hit;

    private Animator anim;
    private BoxCollider2D boxCollider;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        boxCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if (hit) return;

        transform.Translate(speed * Time.deltaTime * direction, 0, 0);

        currentLifetime += Time.deltaTime;
        if (currentLifetime > lifetime)
            gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        hit = true;
        boxCollider.enabled = false;
        anim.SetTrigger("explode");

        // Use CompareTag instead of == for better performance
        if (collision.CompareTag("Enemy"))
            collision.GetComponent<Health>()?.TakeDamage(damage);
    }

    public void SetDirection(float _direction)
    {
        currentLifetime = 0;
        direction = _direction;
        hit = false;
        gameObject.SetActive(true);
        boxCollider.enabled = true;

        // Flip sprite to match direction
        Vector3 scale = transform.localScale;
        if (Mathf.Sign(scale.x) != _direction)
            scale.x = -scale.x;
        transform.localScale = scale;
    }

    private void Deactivate()
    {
        gameObject.SetActive(false);
    }
}