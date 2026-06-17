using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Bullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 20f;
    public float destroyTime = 10f;
    private int damage = 1;

    public void Do(Vector2 direction, int damage)
    {
        this.damage = damage;
        rb.AddForce(Vector2.Normalize(direction) * speed, ForceMode2D.Impulse);
        StartCoroutine(DestroyTimer());
    }

    private IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(destroyTime);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && collision.TryGetComponent(out HpManager hpManager))
        {
            hpManager.TakeDamage(damage);

            StopAllCoroutines();
            Destroy(this.gameObject);
        }
    }
}
