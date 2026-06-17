using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class CenserAttack : MonoBehaviour
{
    public GunRotate gunRotate;
    public TrailRenderer trailRenderer;
    public Animator animator;
    public Transform CenserChain;

    public float attackTime = 0.5f;
    public float spinSpeed = 2000f;
    public float spinAcceleration = 10f;
    public float attackWhenSpinSpeedModifier = 0.9f;
    public float spinSpeedModifier = 0;

    [Space]
    public int damage = 1;
    public LayerMask enemyLayer;
    public float attackRange = 2f;
    public int rayCount = 5;
    public float attackAngle = 60f;
    public bool debug = true;

    private bool isAttacking = false;
    private float spinAngle = 0;
    private bool isAutoShooting = false;

    private void Update()
    {
        if (!isAttacking && isAutoShooting)
        {
            trailRenderer.emitting = true;
            spinSpeedModifier = Mathf.Lerp(spinSpeedModifier, 1f, Time.deltaTime * spinAcceleration);
        }
        else
        {
            trailRenderer.emitting = false;
            spinSpeedModifier = 0;
            spinAngle = 0;

            //spinSpeedModifier = Mathf.Lerp(spinSpeedModifier, 0, Time.deltaTime * spinAcceleration);
        }

        if (!isAttacking) Rotate();
    }

    public void Attack(InputAction.CallbackContext cntxt)
    {
        if (cntxt.performed) isAutoShooting = true;
        else if (cntxt.canceled && spinSpeedModifier >= attackWhenSpinSpeedModifier)
        {
            StartCoroutine(DoAttack());
            isAutoShooting = false;
        }
        else isAutoShooting = false;
    }

    private IEnumerator DoAttack()
    {
        isAttacking = true;
        transform.rotation = Quaternion.AngleAxis(gunRotate.angle, Vector3.forward);
        animator.SetTrigger("IsAttack");
        transform.localScale = Vector2.one * attackRange * 0.75f;

        DealFanDamage();

        yield return new WaitForSeconds(attackTime);

        transform.localScale = Vector2.one;
        isAttacking = false;
    }

    private void DealFanDamage()
    {
        Vector2 baseDirection = gunRotate.shotDirection;
        HashSet<HpManager> hitEnemies = new HashSet<HpManager>();
        HashSet<EnemyBullet> hitBullets = new HashSet<EnemyBullet>();

        for (int i = 0; i < rayCount; i++)
        {
            Vector2 direction = GetFanDirection(baseDirection, i);

            RaycastHit2D hit = Physics2D.Raycast(
                transform.position,
                direction,
                attackRange,
                enemyLayer
            );

            if (hit.collider != null)
            {
                if(hit.collider.TryGetComponent(out HpManager hpManager)) {
                    hitEnemies.Add(hpManager);
                }
                else if(hit.collider.TryGetComponent(out EnemyBullet bullet)) {
                    hitBullets.Add(bullet);
                }
            }
        }

        foreach (var enemy in hitEnemies)
        {
            enemy.TakeDamage(damage);
        }
        foreach (var bullet in hitBullets)
        {
            Destroy(bullet.gameObject);
        }

        print("piu");
    }

    private Vector2 GetFanDirection(Vector2 baseDirection, int index)
    {
        if (rayCount <= 1)
            return baseDirection.normalized;

        float halfAngle = attackAngle * 0.5f;
        float step = attackAngle / (rayCount - 1);
        float angleOffset = -halfAngle + step * index;

        return RotateDirection(baseDirection, angleOffset);
    }

    private Vector2 RotateDirection(Vector2 direction, float angleDegrees)
    {
        float rad = angleDegrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);

        return new Vector2(
            direction.x * cos - direction.y * sin,
            direction.x * sin + direction.y * cos
        ).normalized;
    }

    private Vector2 GetGizmoBaseDirection()
    {
        if (gunRotate != null && Application.isPlaying)
            return gunRotate.shotDirection.normalized;

        return transform.right;
    }

    private void OnDrawGizmos()
    {
        if (!debug)
            return;

        Vector2 origin = transform.position;
        Vector2 baseDirection = GetGizmoBaseDirection();

        Gizmos.color = Color.red;

        for (int i = 0; i < rayCount; i++)
        {
            Vector2 direction = GetFanDirection(baseDirection, i);
            Gizmos.DrawLine(origin, origin + direction * attackRange);
        }

        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Vector2 leftDir = RotateDirection(baseDirection, -attackAngle * 0.5f);
        Vector2 rightDir = RotateDirection(baseDirection, attackAngle * 0.5f);
        Gizmos.DrawLine(origin, origin + leftDir * attackRange);
        Gizmos.DrawLine(origin, origin + rightDir * attackRange);
    }

    private void Rotate()
    {
        float rotationModifer = -1f;

        if (Mathf.Abs(gunRotate.angle) > 90f)
        {
            rotationModifer = 1f;
            CenserChain.localScale = new Vector2(1f, -1f);
        }
        else CenserChain.localScale = Vector2.one;

        spinAngle += spinSpeed * Time.deltaTime * rotationModifer * spinSpeedModifier;
        transform.rotation = Quaternion.AngleAxis(spinAngle, Vector3.forward);
    }
}
