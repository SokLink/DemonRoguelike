using System.Collections;
using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public Rigidbody2D rb;
    public float speed = 10f;
    public float destroyTime = 10f;

    private int damage;

    public void Do(Vector2 direction, int damage)
    {
        this.damage = damage;

        rb.AddForce(Vector2.Normalize(direction) * speed, ForceMode2D.Impulse);
        StartCoroutine(DestroyTimer());

        if (direction.x < 0) transform.localScale = new Vector2(-1, 1);
    }

    private IEnumerator DestroyTimer()
    {
        yield return new WaitForSeconds(destroyTime);
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision && 
            collision.gameObject.CompareTag("Player") &&
            collision.TryGetComponent(out PlayerHPManager hpManager))
        {
            hpManager.TakeDamage(damage);

            StopAllCoroutines();
            Destroy(this.gameObject);
        }
    }
}
