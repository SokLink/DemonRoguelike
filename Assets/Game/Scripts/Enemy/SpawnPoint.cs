using System.Collections;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public IEnumerator DestroyTimer(float time, Enemy enemyToSpawn, GameManager gameManager)
    {
        yield return new WaitForSeconds(time);

        Enemy newEnemy = Instantiate(enemyToSpawn, transform.position, Quaternion.identity, null);
        gameManager.AddEnemyToBoardList(newEnemy);

        Destroy(gameObject);
    }
}
