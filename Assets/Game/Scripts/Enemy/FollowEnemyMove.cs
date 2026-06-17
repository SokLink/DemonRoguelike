using UnityEngine;

public class FollowEnemyMove : MonoBehaviour
{
    public Transform target;
    public Enemy enemy;
    public Rigidbody2D rb;
    public float speed = 3f;
    public float followDistance = 1f;

    public void FixedUpdate()
    {
        if (target == null) target = Player.Instance.transform;

        if (enemy.canMove)
        {
            Vector2 moveDir = Vector2.Normalize(target.position - transform.position);
            float distanceToTarget = (target.position - transform.position).magnitude;

            if (distanceToTarget <= followDistance) moveDir = Vector2.zero;

            rb.linearVelocity = moveDir * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        //if      (rb.linearVelocityX < 0) transform.localScale = new Vector2(-1f, 1f);
        //else if (rb.linearVelocityX > 0) transform.localScale = Vector2.one;
    }
}
