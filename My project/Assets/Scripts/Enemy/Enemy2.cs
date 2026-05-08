using UnityEngine;

public class Enemy2 : MonoBehaviour
{
    Transform player;

    /// <summary>
    /// 速さ
    /// </summary>
    public float speed = 3;

    /// <summary>
    /// hp
    /// </summary>
    public float hp = 3;

    /// <summary>
    /// ジグザグの幅
    /// </summary>
    public float zigzagWidth = 2f;

    /// <summary>
    /// ジグザグの速さ
    /// </summary>
    public float zigzagSpeed = 5f;

    float timeOffset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;

        // 敵ごとに動きをずらす
        timeOffset = Random.Range(0f, 100f);
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        // プレイヤー方向
        Vector3 dir = (player.position - transform.position).normalized;

        // 横方向
        Vector3 side = Vector3.Cross(dir, Vector3.up);

        // Sin波で横移動
        float zigzag =
            Mathf.Sin(Time.time * zigzagSpeed + timeOffset)
            * zigzagWidth;

        // 最終移動方向
        Vector3 moveDir = dir + side * zigzag;

        transform.position +=
            moveDir.normalized * speed * Time.deltaTime;
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;

        if (hp <= 0)
        {
            ScoreManager.instance.AddScore(10); // 加点
            Destroy(gameObject);
        }
    }
}

