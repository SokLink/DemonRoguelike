using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class HpManager : MonoBehaviour
{
    public int maxHP = 1;
    public int curHP;
    public float deathTime = 0.1f;
    public Enemy enemy;
    [Space]
    public SpriteRenderer sp;
    public ParticleSystem deathParticles;

    private void Start()
    {
        curHP = maxHP;
    }

    public void TakeDamage(int damage)
    {
        curHP -= damage;
        StartCoroutine(DamageEffect());

        if (curHP <= 0) StartCoroutine(Death());
    }

    public IEnumerator DamageEffect()
    {
        sp.color = new Color(255f, 255f, 255f);
        yield return new WaitForSeconds(0.1f);
        sp.color = Color.white;
    }

    public IEnumerator Death()
    {
        deathParticles.Play();

        yield return new WaitForSeconds(deathTime);

        enemy.OnDeath?.Invoke(enemy);
        gameObject.SetActive(false);

        yield return new WaitForSeconds(1f);

        Destroy(gameObject);
    }
}
