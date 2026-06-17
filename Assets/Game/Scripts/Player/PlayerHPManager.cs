using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class PlayerHPManager : MonoBehaviour
{
    public int maxHP = 6;
    public int curHP;
    public float deathTime = 0.1f;
    [Space]
    public SpriteRenderer sp;
    //public ParticleSystem deathParticles;
    [Space]
    public UnityAction OnDeath;

    public static PlayerHPManager instance;
    public int buffHP = 0;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        curHP = maxHP + buffHP;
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
        //print("death");
        //yield return null;

        //deathParticles.Play();

        yield return new WaitForSeconds(deathTime);

        OnDeath?.Invoke();
        gameObject.SetActive(false);
    }
}
