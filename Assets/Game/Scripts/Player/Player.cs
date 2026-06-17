using UnityEngine;

public class Player : MonoBehaviour
{
    public static Player Instance;
    public bool canAttack = true;
    public bool canMove = true;

    private void Awake()
    {
        Instance = this;
    }
}
