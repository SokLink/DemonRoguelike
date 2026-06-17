using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class PistolEnemyAttack : MonoBehaviour
{
    public Transform target;
    public EnemyBullet bullet;
    public LayerMask targetLayer;
    public float attackRadius = 1f;
    [Space]
    public float attackCooldown = 2f;
    public int damage = 1;
    [Space]
    public int bulletsInShot = 1;
    public float bulletDeviation = 15f;
    [Space]
    public bool useAttackPerMove = true;
    public int bulletsPerMove = 1;
    public float delayPerMove = 0.5f;
    [Space]
    public bool considerTargetSpeed = false;
    //public float considerSpeedModifier = 3f;
    [Space]
    public Enemy enemy;
    public Transform axisTF;
    public Transform pistolTF;
    public Transform enemyTF;
    [Space]
    public float recoilAngle = 35f;
    public ParticleSystem shotParticles;
    public Light2D shootLight;

    private Vector2 shootDirection;
    private bool isAttackCooldown = false;

    private void Update()
    {
        if (target == null) target = Player.Instance.transform;

        RotatePistol();

        if (enemy.canAttack && !isAttackCooldown
            && Physics2D.CircleCast(transform.position, attackRadius, Vector2.one, 1f, targetLayer))
        {
            if (useAttackPerMove) StartCoroutine(AttackPerMove());
            else StartCoroutine(Attack());
        }
    }

    private IEnumerator Attack()
    {
        isAttackCooldown = true;
        Shot();

        yield return new WaitForSeconds(attackCooldown);

        isAttackCooldown = false;
    }

    private IEnumerator AttackPerMove()
    {
        isAttackCooldown = true;
        enemy.canAttack = false;
        enemy.canMove = false;

        yield return new WaitForSeconds(delayPerMove / 2);

        for (int i = 0; i < bulletsPerMove; i++)
        {
            Shot();
            yield return new WaitForSeconds(attackCooldown);
        }

        yield return new WaitForSeconds(delayPerMove / 2);

        enemy.canMove = true;
        isAttackCooldown = false;
    }

    private void Shot()
    {
        bool isNeg = false;
        Vector2 shootDir = Vector2.Normalize(target.position - transform.position);
        Vector2 shootDirNeg = Vector2.Normalize(target.position - transform.position);

        if (bulletsInShot % 2 == 0)
        {
            shootDir = Quaternion.Euler(0, 0, bulletDeviation / 2) * shootDir;
            shootDirNeg = Quaternion.Euler(0, 0, bulletDeviation / 2) * shootDirNeg;
        }

        for (int i = 0; i < bulletsInShot; i++)
        {
            if (considerTargetSpeed &&
            target.TryGetComponent(out Rigidbody2D rb))
            {
                shootDir = shootDirNeg = Vector2.Normalize(
                    (Vector2)(target.position - transform.position) +
                    rb.linearVelocity);
            }

            EnemyBullet newBullet = Instantiate(bullet, pistolTF.position, axisTF.rotation, null);
            if (isNeg)
            {
                newBullet.Do(shootDirNeg, damage);
                shootDir = Quaternion.Euler(0, 0, bulletDeviation) * shootDir;
            }
            else
            {
                newBullet.Do(shootDir, damage);
                shootDirNeg = Quaternion.Euler(0, 0, -bulletDeviation) * shootDirNeg;
            }

            isNeg = !isNeg;
        }

        StartCoroutine(ShootEffects());
    }

    private IEnumerator ShootEffects()
    {
        float curRecoilAngle = recoilAngle;
        if (shootDirection.x < 0) curRecoilAngle = -curRecoilAngle;

        pistolTF.DOLocalRotate(new Vector3(0, 0, curRecoilAngle), 0f);
        pistolTF.DOLocalRotate(Vector2.zero, 0.2f);

        shotParticles.Play();
        shootLight.intensity = 10;

        yield return new WaitForSeconds(0.1f);

        shootLight.intensity = 0;
    }

    private void RotatePistol()
    {
        shootDirection = Vector2.Normalize(target.position - transform.position);

        if (shootDirection.x < 0)
        {
            shootDirection = new Vector2(-shootDirection.x, -shootDirection.y);
            enemyTF.localScale = new Vector2(-1f, 1f);
        }
        else
        {
            enemyTF.localScale = new Vector2(1f, 1f);
        }

        float angle = Mathf.Atan2(shootDirection.y, shootDirection.x) * Mathf.Rad2Deg;
        axisTF.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
