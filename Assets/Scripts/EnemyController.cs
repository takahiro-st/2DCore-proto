using System.Collections;
using UnityEngine;


public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int maxHp = 3;
    public float knockbackForce = 5f;

    private int currentHp;
    private Vector3 startPos;
    private Rigidbody2D rb;
    private bool isKnockback = false;

    void Start()
    {
        currentHp = maxHp;
        startPos = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (isKnockback) return;

        float move = Mathf.Sin(Time.time) * moveSpeed * Time.deltaTime;
        transform.Translate(new Vector3(move, 0f, 0f));
    }

    public void TakeDamage(Vector2 attackerPos)
    {
      Debug.Log("TakeDamage called");
        currentHp--;

        // ノックバック処理
        Vector2 knockbackDir = (Vector2)(transform.position - (Vector3)attackerPos).normalized;
        StartCoroutine(Knockback(knockbackDir));

        if (currentHp <= 0)
        {
            Die();
        }
    }

    private IEnumerator Knockback(Vector2 direction)
    {
        isKnockback = true;
        rb.AddForce(direction * knockbackForce, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.2f); // のけぞり時間

        rb.linearVelocity = Vector2.zero;
        isKnockback = false;
    }

    public void Die()
    {
        gameObject.SetActive(false);
        Invoke(nameof(Respawn), 2f);
    }

    void Respawn()
    {
        currentHp = maxHp;
        transform.position = startPos;
        gameObject.SetActive(true);
    }
}
