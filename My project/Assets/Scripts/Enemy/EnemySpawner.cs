using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject enemyPrefab2;

    public float range = 10f;

    public float minSpeed = 1f;
    public float maxSpeed = 7f;

    void Start()
    {
        InvokeRepeating("Spawn", 1f, 2f);
    }

    void Spawn()
    {
        // ランダム位置
        Vector3 pos = new Vector3(
            Random.Range(-range, range),
            0,
            Random.Range(-range, range)
        );

        // ランダムで敵選択
        GameObject prefab;

        if (Random.Range(0, 2) == 0)
        {
            prefab = enemyPrefab;
        }
        else
        {
            prefab = enemyPrefab2;
        }

        // 選ばれたPrefabを生成
        GameObject enemyObj =
            Instantiate(prefab, pos, Quaternion.identity);

        // Enemy.cs が付いてる場合
        Enemy enemy = enemyObj.GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.speed =
                Random.Range(minSpeed, maxSpeed);
        }

        // Enemy2.cs が付いてる場合
        Enemy2 enemy2 = enemyObj.GetComponent<Enemy2>();

        if (enemy2 != null)
        {
            enemy2.speed =
                Random.Range(minSpeed, maxSpeed);
        }
    }
}