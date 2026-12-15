using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour 
{
    [SerializeField] private Image fill;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private TMP_Text enemyLabelText;
    [SerializeField] private Color greenColor;
    [SerializeField] private Color redColor;

    private void OnEnable() 
    {
        GameController.Instance.OnEnemyGetHurt += damage => { OnHealthChange(damage); };
        OnHealthChange();
    }

    private void OnHealthChange(int damage = 0)
    {
        BaseEnemy enemy = GameController.Instance.enemy;

        if (GameController.Instance.turnCount <= 1)
        {
            enemyLabelText.text = enemy.enemyName;
            hpText.text = enemy.enemyHp + " / " + enemy.maxEnemyHp;
            fill.rectTransform.localScale = new Vector3(0, fill.rectTransform.localScale.y, fill.rectTransform.localScale.z);
        }
        else
        {
            float fillAmount;
            if (enemy.enemyHp >= 0)
            {
                fillAmount = 1f * (enemy.maxEnemyHp - enemy.enemyHp) / enemy.maxEnemyHp;
            }
            else
            {
                fillAmount = 1f + (enemy.maxEnemyHp - enemy.enemyHp) / (10f * enemy.maxEnemyHp);  // overfilling amount grows slower
            } 

            // lerp the fill scale
            StartCoroutine(VisualController.Instance.LerpFloat(start:0f, target:fillAmount, duration:1.5f, (shownFillAmount) =>
            {
                fill.rectTransform.localScale = new Vector3(shownFillAmount, fill.rectTransform.localScale.y, fill.rectTransform.localScale.z);
                fill.color = fillAmount < 0 ? greenColor : redColor;
            }
            ));

            hpText.text = enemy.enemyHp + " / " + enemy.maxEnemyHp;

            VisualController.Instance.GenerateDamageText(damage);
        }
    }

    private void OnDisable() {
        GameController.Instance.OnEnemyGetHurt -= damage => { OnHealthChange(damage); };
    }
}