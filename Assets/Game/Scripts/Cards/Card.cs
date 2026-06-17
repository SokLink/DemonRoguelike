using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    public string CardName = "+1bullet";
    public UnityAction<Card> OnCardDo;

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(Do);
    }

    public void Do()
    {
        switch (CardName)
        {
            //—“¿¡»À‹Õ€≈
            case "+1bullet":
                GunShoot.instance.buffBulletCount += 1;
                GunShoot.instance.CurBulletCount += 1;
                DoDop();
                break;

            case "+1hp":
                PlayerHPManager.instance.buffHP += 1;
                PlayerHPManager.instance.curHP += 1;
                DoDop();
                break;

            case "+1moveSpeed":
                PlayerMove.instance.buffSpeed += 1;
                DoDop();
                break;

            case "-0.1secReload":
                GunShoot.instance.buffReload -= 0.1f;
                DoDop();
                break;

            case "+1damage":
                GunShoot.instance.buffDamage += 1;
                DoDop();
                break;

            case "dodge":
                print("dodge");
                DoDop();
                break;

            //Õ≈—“¿¡»À‹Õ€≈
            case "vampire":
                print("vampire");
                DoDop();
                break;
        }
    }


    private void DoDop()
    {
        OnCardDo?.Invoke(this);
        Destroy(gameObject);
    }
}
