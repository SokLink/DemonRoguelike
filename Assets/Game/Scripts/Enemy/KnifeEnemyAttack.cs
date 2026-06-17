using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class KnifeEnemyAttack : MonoBehaviour
{
    public Transform target;
    public LayerMask targetLayer;
    public float attackRadius = 1f;
    [Space]
    public float attackTime = 0.5f;
    public float attackCooldown = 0.5f;
    public float cantMoveTime = 0.75f;
    public int damage = 1;
    [Space]
    public Enemy enemy;
    public Transform axisTF;
    [Space]
    public Animator attackAnimator;

    private bool isAttackCooldown = false;

    private void Update()
    {
        if (target == null) target = Player.Instance.transform;

        RotateKnife();

        if (enemy.canAttack && !isAttackCooldown
            && Physics2D.CircleCast(transform.position, attackRadius, Vector2.one, 1f, targetLayer))
        {
            StartCoroutine(Attack());
        }
    }

    private void RotateKnife()
    {
        Vector2 dir = Vector2.Normalize(target.position - transform.position);

        if (dir.x < 0)
        {
            dir = new Vector2(-dir.x, -dir.y);
            transform.localScale = new Vector2(-1f, 1f);
        }
        else
        {
            transform.localScale = new Vector2(1f, 1f);
        }

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        axisTF.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private IEnumerator Attack()
    {
        isAttackCooldown = true;
        attackAnimator.SetTrigger("DoAttack");
        StartCoroutine(MoveStoper());

        yield return new WaitForSeconds(attackTime/2);

        RaycastHit2D hitTarget = 
            Physics2D.CircleCast(transform.position, attackRadius, Vector2.one, 1f, targetLayer);
        if (hitTarget && hitTarget.transform.TryGetComponent(out PlayerHPManager hp)) 
            hp.TakeDamage(damage);

        yield return new WaitForSeconds(attackTime/2);
        yield return new WaitForSeconds(attackCooldown);

        isAttackCooldown = false;
    }

    private IEnumerator MoveStoper()
    {
        enemy.canMove = false;
        yield return new WaitForSeconds(cantMoveTime);
        enemy.canMove = true;
    }
}
