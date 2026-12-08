using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour 
{
    [SerializeField] private Image fill;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Color greenColor;
    [SerializeField] private Color redColor;

    private void OnEnable() {
        GameController.Instance.OnEnemyGetHurt.AddListener(OnHealthChange);
        OnHealthChange();
    }

    private void OnHealthChange()
    {
        float fillAmount = (1f * GameController.Instance.enemy.maxEnemyHp - GameController.Instance.enemy.enemyHp) / GameController.Instance.enemy.maxEnemyHp;
        Debug.Log(fillAmount);

        float shownFillAmount = 0f;
        float timeElapsed = 0f;
        while (shownFillAmount < fillAmount)
        {
            shownFillAmount = Mathf.Lerp(shownFillAmount, fillAmount, timeElapsed * 10);
            fill.rectTransform.localScale = new Vector3(shownFillAmount, fill.rectTransform.localScale.y, fill.rectTransform.localScale.z);
            timeElapsed += Time.deltaTime;
        }

        fill.rectTransform.localScale = new Vector3(fillAmount, fill.rectTransform.localScale.y, fill.rectTransform.localScale.z);
        fill.color = fillAmount < 0 ? greenColor : redColor;
        hpText.text = GameController.Instance.enemy.enemyHp + " / " + GameController.Instance.enemy.maxEnemyHp;
    }

    private void OnDisable() {
        GameController.Instance.OnEnemyGetHurt.RemoveListener(OnHealthChange);
    }
}