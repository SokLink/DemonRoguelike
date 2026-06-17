using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlowMenuTranparencyChange : MonoBehaviour
{
    public Image panelImage;
    public Image buttonImage;
    public TextMeshProUGUI textTMP;
    public TextMeshProUGUI buttonText;
    public float activateSpeed = 20f;

    public Color defaultPanelColor;
    public Color defaultPanelTextColor;
    public Color defaultButtonColor;
    public Color defaultButtonTextColor;

    void OnEnable()
    {
        //defaultPanelColor = panelImage.color;
        //defaultPanelTextColor = buttonImage.color;
        //if (buttonImage != null) defaultButtonColor = textTMP.color;
        //if (buttonText != null) defaultButtonTextColor = buttonText.color;

        StartCoroutine(Change());
    }

    private IEnumerator Change()
    {
        while (panelImage.color.a < 255)
        {
            //panelImage.color += defaultPanelColor * Time.deltaTime * activateSpeed;
            //textTMP.color += defaultPanelTextColor * Time.deltaTime * activateSpeed;
            //if (buttonImage != null) buttonImage.color += defaultButtonColor * Time.deltaTime * activateSpeed;
            //if (buttonText != null) buttonText.color += defaultButtonTextColor * Time.deltaTime * activateSpeed;
            //yield return null;

                                     panelImage.color  = Color.Lerp(panelImage.color,  defaultPanelColor,      Time.deltaTime * activateSpeed);
                                     textTMP.color     = Color.Lerp(textTMP.color,     defaultPanelTextColor,  Time.deltaTime * activateSpeed);
            if (buttonImage != null) buttonImage.color = Color.Lerp(buttonImage.color, defaultButtonColor,     Time.deltaTime * activateSpeed);
            if (buttonText != null)  buttonText.color  = Color.Lerp(buttonText.color,  defaultButtonTextColor, Time.deltaTime * activateSpeed);
            yield return null;
        }
    }
}
