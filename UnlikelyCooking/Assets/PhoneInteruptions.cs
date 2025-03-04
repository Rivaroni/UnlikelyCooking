using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Yarn.Unity;

public class PhoneInteruptions : MonoBehaviour
{
    public int maxTexts;
    public string[] textMessages;
    public Vector2 spacing;
    public Vector2 interuptionsMinMax;
    public Sprite currentTextSprite, pushedTextSprite;
    public List<Image> pushedTexts = new List<Image>();
    public Image currentText;
    public GameObject currentTextPrefab;

    private int currentTextMessage;

    private void Start()
    {
        //StartInteruptions();
    }

    public void StartInteruptions()
    {
        StartCoroutine(Interuptions());
    }

    private IEnumerator Interuptions()
    {
        currentText = Instantiate(currentTextPrefab, transform.position - Vector3.up * spacing.y, Quaternion.identity, transform).GetComponent<Image>();
        currentText.rectTransform.DOMoveY(currentText.transform.position.y + spacing.y, 0.1f);
        currentText.GetComponent<CanvasGroup>().DOFade(1, 0.2f);

        currentText.GetComponentInChildren<TextMeshProUGUI>().text = textMessages[currentTextMessage];
        currentTextMessage++;

        yield return new WaitForSeconds(Random.Range(interuptionsMinMax.x, interuptionsMinMax.y));
        while (true)
        {
            currentText.transform.position += Vector3.up * spacing.x;
            currentText.sprite = pushedTextSprite;
            pushedTexts.Add(currentText);

            for (int i = 0; i < pushedTexts.Count; i++)
            {
                pushedTexts[i].transform.DOMoveY(pushedTexts[i].transform.position.y + spacing.y, 0.1f);
            }

            currentText = Instantiate(currentTextPrefab, transform.position - Vector3.up * spacing.y, Quaternion.identity, transform).GetComponent<Image>();
            currentText.transform.position += Random.Range(-0.1f, 0.1f) * Vector3.right;
            currentText.rectTransform.DOMoveY(currentText.transform.position.y + spacing.y, 0.1f);
            currentText.GetComponentInChildren<TextMeshProUGUI>().text = textMessages[currentTextMessage];
            currentText.GetComponent<CanvasGroup>().DOFade(1, 0.2f);
            currentTextMessage++;
            if (currentTextMessage >= textMessages.Length)
                currentTextMessage = 0;

            if(pushedTexts.Count >= maxTexts)
            {
                pushedTexts[0].GetComponent<CanvasGroup>().DOFade(0, 0.2f);
                Destroy(pushedTexts[0].gameObject, 0.25f);
                pushedTexts.RemoveAt(0);
            }

            yield return new WaitForSeconds(Random.Range(interuptionsMinMax.x, interuptionsMinMax.y));
        }
    }
}
