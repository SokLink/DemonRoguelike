using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.WebGL;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    public List<GameWave> waves = new List<GameWave>();
    //public List<Enemy> enemyPref;
    public SpawnPoint spawnPoint;
    [Space]
    public Vector2 minDistance;
    public Vector2 maxDistance;
    public float SpawnOffset = 3f;
    [Space]
    public float spawnDelay = 1f;
    public float spawnTime = 2.5f;
    public float spawnTimeOffset = 0.5f;
    public float timeBetweenMiniWaves = 3f;
    [Space]
    public int minEnemySpawnCount = 3;
    public int maxEnemySpawnCount = 10;
    public bool debug = false;
    [Space]
    public Transform cardPanel;
    public List<Card> cards = new List<Card>();
    public int cardCount = 3;
    [Space]
    public GameObject winPanel;
    public GameObject defeatPanel;

    private bool isCardChoised = false;
    private List<Enemy> enemiesOnBoard = new List<Enemy>();
    private List<Card> cardsOnPanel = new List<Card>();

    private void Start()
    {
        PlayerHPManager.instance.OnDeath += Defeat;

        StartCoroutine(Spawn());
    }

    private IEnumerator Spawn()
    {
        foreach(GameWave wave in waves)
        {
            foreach (MiniWave miniWave in wave.miniWaves)
            {
                yield return new WaitForSeconds(timeBetweenMiniWaves);

                //ƒŒ¡¿¬»“‹ —œ¿¬Õ Œ¡ﬂ«¿“≈À‹Õ€’ ¬–¿√Œ¬

                for (int i = 0; i < miniWave.spawnsCount; i++)
                {
                    Vector2 randomPos = new Vector2(
                    Random.Range(-maxDistance.x / 2, maxDistance.x / 2),
                    Random.Range(-maxDistance.y / 2, maxDistance.y / 2));

                    int enemyCountSingle = Random.Range(minEnemySpawnCount, maxEnemySpawnCount);

                    for (int j = 0; j < enemyCountSingle; j++)
                    {
                        int randomEnemy = Random.Range(0, miniWave.enemies.Count);

                        Vector2 offsetPos = randomPos +
                            new Vector2(
                                Random.Range(-SpawnOffset, SpawnOffset),
                                Random.Range(-SpawnOffset, SpawnOffset));

                        SpawnPoint newpoint = Instantiate(spawnPoint, offsetPos, Quaternion.identity, null);
                        newpoint.StartCoroutine(
                            newpoint.DestroyTimer(
                                spawnTime + Random.Range(-spawnTimeOffset, spawnTimeOffset),
                                miniWave.enemies[randomEnemy],
                                this));
                    }

                    yield return new WaitForSeconds(spawnDelay);
                }
            }

            while (enemiesOnBoard.Count > 0) yield return null;
            enemiesOnBoard.Clear();

            yield return new WaitForSeconds(1f);

            Player.Instance.canAttack = false;
            List<Card> choisedCards = new List<Card>(cards);

            for (int i = 0; i < cardCount; i++)
            {
                int randomCardId = Random.Range(0, choisedCards.Count);

                Card newCard = Instantiate(choisedCards[randomCardId], Vector2.zero, Quaternion.identity, cardPanel);
                newCard.GetComponent<RectTransform>().localScale = Vector2.one;

                newCard.OnCardDo += CardChoised;
                cardsOnPanel.Add(newCard);

                choisedCards.RemoveAt(randomCardId);
            }

            while(!isCardChoised) yield return null;

            for(int i = 0;i < cardsOnPanel.Count;i++)
            {
                Destroy(cardsOnPanel[i].gameObject);
            }

            Player.Instance.canAttack = true;
            cardsOnPanel.Clear();
            isCardChoised = false;
        }

        Player.Instance.canAttack = false;
        winPanel.SetActive(true);
    }

    public void AddEnemyToBoardList(Enemy enemy)
    {
        enemiesOnBoard.Add(enemy);
        enemy.OnDeath += RemoveEnemyFromBoardList;
    }

    private void RemoveEnemyFromBoardList(Enemy enemy)
    {
        enemy.OnDeath -= RemoveEnemyFromBoardList;
        enemiesOnBoard.Remove(enemy);
    }

    private void CardChoised(Card card)
    {
        isCardChoised = true;
        card.OnCardDo -= CardChoised;
        cardsOnPanel.Remove(card);
    }

    private void Defeat()
    {
        defeatPanel.SetActive(true);
    }

    //private IEnumerator Spawn()
    //{
    //    while(true)
    //    {
    //        Vector2 randomPos = new Vector2(
    //        Random.Range(-maxDistance.x / 2, maxDistance.x / 2),
    //        Random.Range(-maxDistance.y / 2, maxDistance.y / 2));

    //        int enemyCount = Random.Range(minEnemySpawnCount, maxEnemySpawnCount);

    //        for (int i = 0; i < enemyCount; i++)
    //        {
    //            int randomEnemy = Random.Range(0, enemyPref.Count);

    //            Vector2 offsetPos = randomPos + 
    //                new Vector2(
    //                    Random.Range(-SpawnOffset, SpawnOffset), 
    //                    Random.Range(-SpawnOffset, SpawnOffset));

    //            SpawnPoint newpoint = Instantiate(spawnPoint, offsetPos, Quaternion.identity, null);
    //            newpoint.StartCoroutine(
    //                newpoint.DestroyTimer(
    //                    spawnTime + Random.Range(-spawnTimeOffset, spawnTimeOffset), 
    //                    enemyPref[randomEnemy]));

    //            yield return null;
    //        }

    //        yield return new WaitForSeconds(spawnTime);
   
    //        //HpManager enemy = Instantiate(enemyPref[randomEnemy], randomPos, Quaternion.identity, null);
    //        //killStrike.LinkEnemy(enemy);
    //        //if (randomPos.x > 0) enemy.transform.localScale = new Vector2(-1f, 1f); 

    //        yield return new WaitForSeconds(spawnDelay);
    //    }
    //}

    private void OnDrawGizmos()
    {
        if (debug)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(Vector2.zero, minDistance);
            Gizmos.DrawWireCube(Vector2.zero, maxDistance);
        }
    }
}

[Serializable]
public class GameWave
{
    public List<MiniWave> miniWaves = new List<MiniWave>();
}

[Serializable]
public class MiniWave
{
    public float spawnsCount = 10;
    public List<Enemy> enemies = new List<Enemy>();
    public List<RequiredEnemy> requiredEnemies = new List<RequiredEnemy>();
}

[Serializable]
public class RequiredEnemy
{
    public Enemy enemy;
    public int count;
}
