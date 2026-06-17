using DG.Tweening;
using System.Collections;
using UnityEngine;

public class WanderingEnemyMove : MonoBehaviour
{
    public Enemy enemy;
    public float moveTime = 1f;
    public float stopTime = 0.2f;
    public float wanderingDistance = 3f;

    private Vector2 startPos;
    private bool isMoveCooldown = false;

    private void Start()
    {
        startPos = transform.position;
    }

    public void FixedUpdate()
    {
        if (enemy.canMove &&
            !isMoveCooldown)
        //if (enemy.canMove)
        {
            StartCoroutine(Move());
        }     
    }

    private IEnumerator Move()
    {
        isMoveCooldown = true;
        enemy.canAttack = false;

        Vector2 movePos = new Vector2(
            startPos.x + Random.Range(-wanderingDistance, wanderingDistance),
            startPos.y + Random.Range(-wanderingDistance, wanderingDistance));
        transform.DOMove(movePos, moveTime);

        yield return new WaitForSeconds(moveTime);

        enemy.canAttack = true;

        yield return new WaitForSeconds(stopTime);

        isMoveCooldown = false;
    }
}
