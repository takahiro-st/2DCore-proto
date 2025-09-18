using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float attackRange = 1.5f;
    public GameObject attackEffectPrefab; // 攻撃エフェクト（省略可能）

    void Update()
    {
        // 移動処理
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");
        Vector2 move = new Vector2(moveX, moveY).normalized;
        transform.Translate(move * moveSpeed * Time.deltaTime);

        // 攻撃処理
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Attack();
        }
    }

    void Attack()
    {
        // 半径 attackRange 内の敵を探す
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D enemy in hitEnemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                enemy.GetComponent<EnemyController>()?.Die();
            }
        }

        // 攻撃エフェクト（任意）
        // Instantiate(attackEffectPrefab, transform.position, Quaternion.identity);
    }

    // 攻撃範囲の可視化（Gizmos）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
