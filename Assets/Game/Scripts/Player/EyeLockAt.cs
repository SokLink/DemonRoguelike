using UnityEngine;
using UnityEngine.InputSystem;

public class EyeLockAt : MonoBehaviour
{
    public Transform axisTF;
    public Transform eyeTF;
    public SpriteRenderer eyeSR;
    public Vector2 lockDirection;
    private Vector2 eyePos;

    private void Start()
    {
        eyePos = eyeTF.position;
    }

    void Update()
    {
        lockDirection = (Camera.main.ScreenToWorldPoint(Mouse.current.position.value) - transform.position).normalized;
        float angle = Mathf.Atan2(lockDirection.y, lockDirection.x) * Mathf.Rad2Deg;
        axisTF.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        //eyeTF.rotation = Quaternion.AngleAxis(angle, Vector3.forward);

        eyeSR.flipX = Mathf.Abs(angle) > 90f;

        if (Mathf.Abs(angle) > 90f) axisTF.position = new Vector2(-eyePos.x, eyePos.y) + (Vector2)transform.position;
        else axisTF.position = eyePos + (Vector2)transform.position;
    }
}
