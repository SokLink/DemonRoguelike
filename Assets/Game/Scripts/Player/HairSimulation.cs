using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class HairSimulation : MonoBehaviour
{
    public Transform axisTF;
    public GunRotate gunRotate;
    public SpriteRenderer hatSR;
    public SpriteRenderer hat2LayerSR;
    public float simulationSpeed = 1f;
    public float angle = 45f;
    public float minOffset = -10f;
    public float maxOffset = 10f;
    public float offsetDelay = 1f;
    private Vector2 playerMove;
    private float randomOffset = 0f;

    private void Start()
    {
        StartCoroutine(RandomiseOffset());
    }

    public void CheckPlayerMove(InputAction.CallbackContext cntxt)
    {
        playerMove = cntxt.ReadValue<Vector2>();
    }

    private void Update()
    {

        if (Mathf.Abs(gunRotate.angle) > 90f) hatSR.transform.localScale = new Vector2(-1, 1);
        else hatSR.transform.localScale = Vector2.one;

        if (playerMove.x > 0)
        {
            axisTF.rotation = Quaternion.Lerp(axisTF.rotation, Quaternion.AngleAxis((-angle + randomOffset), Vector3.forward), Time.deltaTime * simulationSpeed);
        }
        else if (playerMove.x < 0)
        {
            axisTF.rotation = Quaternion.Lerp(axisTF.rotation, Quaternion.AngleAxis((angle + randomOffset), Vector3.forward), Time.deltaTime * simulationSpeed);
        }
        else
        {
            axisTF.rotation = Quaternion.Lerp(axisTF.rotation, Quaternion.AngleAxis(0, Vector3.forward), Time.deltaTime * simulationSpeed);
        }
    }

    private IEnumerator RandomiseOffset()
    {
        while(true)
        {
            randomOffset = Random.Range(minOffset, maxOffset);
            yield return new WaitForSeconds(offsetDelay);
        }
    }

    //private void OnEnable()
    //{
    //    playerInput.
    //}
    //private void OnDisable()
    //{
        
    //}
}
