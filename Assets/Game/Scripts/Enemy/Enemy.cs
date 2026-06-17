using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class Enemy : MonoBehaviour
{
    public bool canMove = true;
    public bool canAttack = true;
    public float activateDelay = 0.5f;
    public UnityAction<Enemy> OnDeath;

    private void Start()
    {
        StartCoroutine(ActivateDelay());
    }

    private IEnumerator ActivateDelay()
    {
        canMove = false;
        canAttack = false;
        yield return new WaitForSeconds(activateDelay);
        canMove = true;
        canAttack = true;
    }
}
