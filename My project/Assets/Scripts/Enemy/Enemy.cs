using UnityEngine;

public class Enemy : MonoBehaviour
{
    Transform player;
    public float speed = 2f;//移動速度
    public float hp = 2;    //敵のｈｐ

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;//プレイヤーがいなかったら処理しない

        //追いかける動作
        transform.position = Vector3.MoveTowards(
            transform.position,
            player.position,
            speed * Time.deltaTime
        );
    }
  
    public void TakeDamage(int damage)
    {
        hp -= damage;

        Debug.Log("Enemy HP : " + hp);

        if (hp <= 0)
        {
            ScoreManager.instance.AddScore(10); // 加点
            Destroy(gameObject);
        }
    }
}