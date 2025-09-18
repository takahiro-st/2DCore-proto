using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // 左右にゆらゆら動く
        float move = Mathf.Sin(Time.time) * moveSpeed * Time.deltaTime;
        transform.Translate(new Vector3(move, 0f, 0f));
    }

    public void Die()
    {
        Destroy(gameObject); // 敵を消す処理
    }
}
