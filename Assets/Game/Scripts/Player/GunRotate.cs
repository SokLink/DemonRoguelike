using UnityEngine;
using UnityEngine.InputSystem;

public class GunRotate : MonoBehaviour
{
    public Transform axisTF;
    public SpriteRenderer gunSR;
    public SpriteRenderer playerSR;
    public bool doFlip = true;
    public Vector2 shotDirection;
    public float angle;

    void Update()
    {
        shotDirection = (Camera.main.ScreenToWorldPoint(Mouse.current.position.value) - transform.position).normalized;
        angle = Mathf.Atan2(shotDirection.y, shotDirection.x) * Mathf.Rad2Deg;
        axisTF.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        if (doFlip)
        {
            if (Mathf.Abs(angle) > 90f) gunSR.transform.localScale = new Vector2(1f, -1f);
            else gunSR.transform.localScale = new Vector2(1f, 1f);

            playerSR.flipX = Mathf.Abs(angle) > 90f;
        }
    }
}
