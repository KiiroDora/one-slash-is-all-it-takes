using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VisualController : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform playerHand;

    public GameObject submitButton;

    public int maxSelectableCards = 3;
    public List<SpellCard> selectedCards;
    public TMP_Text selectedCardCountText;

    public Animator playerAnimator;
    public Animator enemyAnimator;
    public Animator spellAnimator;
    public Animator cutinAnimator;
    public Animator overkillAnimator;
    public GameObject cinemaCanvas;

    public Image[] enemyBattleImages;
    public Image playerCutinImage;
    public Image enemyCutinImage;
    public Sprite playerWinCutinSprite;
    public Sprite playerLoseCutinSprite;
    public Sprite enemyWinCutinSprite;
    public Sprite enemyLoseCutinSprite;

    public GameObject healthBar;
    public GameObject damageTextObject;

    public TMP_Text baseDamageText;
    public TMP_Text totalDamageText;

    public static VisualController Instance {get; private set;}


    private void Awake()  // singleton
    { 
        if (Instance != null && Instance != this) 
        { 
            Destroy(this); 
        } 
        else 
        { 
            Instance = this; 
        } 
    }

    void Start()
    {
        selectedCards = new();
        baseDamageText.text = "ATK: " + GameController.Instance.player.baseDmg;
    }

    public void DisableHealthBar()
    {
        healthBar.SetActive(false);
    }

    public void EnableHealthBar()
    {
        healthBar.SetActive(true);
    }

    public void DisableSubmitButton()
    {
        submitButton.SetActive(false);
    }
    public void EnableSubmitButton()
    {
        submitButton.SetActive(true);
    }

    public IEnumerator LerpFloat(float start, float target, float duration, Action<float> callback)
    {
        float time = 0;

        while (time < duration)
        {
            start = Mathf.Lerp(start, target, time / duration);
            time += Time.deltaTime;
            callback.Invoke(start);
            yield return null;
        }
    }

    // sets all enemy sprites to the sprite set on the scriptableobject. 0 -> idle, 1 -> hurt, 2 -> attack
    public void InitializeEnemyVisuals(Sprite[] sprites)  
    {
        for (int i = 0; i < enemyBattleImages.Length; i++)
        {
           enemyBattleImages[i].sprite = sprites[i];
        }
    }

    public void CreateCard(SpellCard card)
    {
        GameController.Instance.handCards.Add(card);
        
        GameObject cardObject = Instantiate(cardPrefab, playerHand);
        card.gameObject = cardObject;  // linking card class and gameobject in this way
        
        Button cardButton = cardObject.GetComponent<Button>();

        cardObject.GetComponentInChildren<TMP_Text>().text = card.cardType.ToString().Substring(0, 3).ToUpper() + " " + card.powerLevel;

        cardButton.onClick.AddListener( () => {
            if (!card.isSelected)
            {
                SelectCard(card);
            }
            else
            {
                DeselectCard(card);
            }
        });
    }

    public void InitializeCardsInHand()  // TODO: replace with draw 5 from deck when deck system is implemented
    {
        CreateCard(new AddCard(UnityEngine.Random.Range(2, 5)));
        CreateCard(new AddCard(UnityEngine.Random.Range(2, 5)));
        CreateCard(new MultiplyCard(UnityEngine.Random.Range(1, 2)));
        CreateCard(new DivideCard(UnityEngine.Random.Range(1, 2)));
        CreateCard(new SubstractCard(UnityEngine.Random.Range(2, 5)));
    }

    public void RemoveCard(SpellCard card)
    {
        GameObject cardToRemove = card.gameObject;
        GameController.Instance.handCards.Remove(card);
        Destroy(cardToRemove);
    }

    public void RemoveCardsRange(int startIndex, int endIndex)
    {
        List<SpellCard> cards = new(GameController.Instance.handCards);
        
        for (int i = startIndex; i < endIndex; i++)
        {
            Debug.Log(cards[i] + "gitti");
            RemoveCard(cards[i]);
        }
    }

    public void RemoveAllCardsInHand()
    {
        List<SpellCard> cards = new(GameController.Instance.handCards);
        foreach (SpellCard card in cards) 
        {
            RemoveCard(card);
        }
    }

    public void SelectCard(SpellCard card)
    {
        if (!GameController.Instance.handCards.Contains(card))
        {
            Debug.Log("hangi kart amk");
            return;
        }

        if (GameController.Instance.currentPhase != GameController.Phase.PLAYER_TURN)
        {
            Debug.Log("can't select cards outside of player turn");
            return;
        }

        if(selectedCards.Count < maxSelectableCards) 
        {
            selectedCards.Add(card);

            UpdateSelectableCardText();
            totalDamageText.text = "TOTAL: " + GameController.Instance.CalculateTotalCardDamage(removeCards: false);

            card.isSelected = true;
            card.gameObject.GetComponent<Button>().image.color = Color.red;

            if(selectedCards.Count >= maxSelectableCards)
            {
                List<SpellCard> nonSelectedCards = GameController.Instance.handCards.FindAll(card => !card.isSelected);
                foreach (SpellCard nonSelectedCard in nonSelectedCards)
                {
                    nonSelectedCard.gameObject.GetComponent<Button>().interactable = false;
                }
                EnableSubmitButton();
            }
        }

        else
        {
            Debug.Log("Already picked maximum amount of cards.");
        }
    }

    public void DeselectCard(SpellCard card)
    {
        if(selectedCards.Count > 0) 
        {
            if(selectedCards.Count >= maxSelectableCards)
            {
                List<SpellCard> nonSelectedCards = GameController.Instance.handCards.FindAll(card => !card.isSelected);
                foreach (SpellCard nonSelectedCard in nonSelectedCards)
                {
                    nonSelectedCard.gameObject.GetComponent<Button>().interactable = true;
                }
                DisableSubmitButton();
            }

            selectedCards.Remove(card);
            
            UpdateSelectableCardText();
            totalDamageText.text = "TOTAL: " + GameController.Instance.CalculateTotalCardDamage(removeCards: false);

            card.isSelected = false;
            card.gameObject.GetComponent<Button>().image.color = Color.white;
        }
    }

    public void EnableAllCardButtons()
    {
        foreach (SpellCard card in GameController.Instance.handCards)
        {
            card.gameObject.GetComponent<Button>().interactable = true;
        }
    }

    public void DisableAllCardButtons()
    {
        foreach (SpellCard card in GameController.Instance.handCards)
        {
            card.gameObject.GetComponent<Button>().interactable = false;
        }
    }

    public void GenerateDamageText(int damage)
    {
        TMP_Text damageText = damageTextObject.GetComponentInChildren<TMP_Text>();
        damageTextObject.SetActive(true);

        string damageString;
        if (damage == 0)
        {
            damageText.color = Color.white;
            damageString = damage.ToString();
        }
        else 
        {
            damageText.color = damage > 0 ? Color.red : Color.green;
            damageString = damage > 0 ? "-" + damage : "+" + Mathf.Abs(damage);
        }
        
        damageText.GetComponentInChildren<TMP_Text>().text = damageString;
    }

    public void DisableDamageText()
    {
        damageTextObject.SetActive(false);
    }

    public void UpdateSelectableCardText()
    {
        if (selectedCards.Count == maxSelectableCards)
        {
            selectedCardCountText.text = "STANDBY";
        }
        else
        {
            selectedCardCountText.text = maxSelectableCards - selectedCards.Count + " More Cards";
        }
    }

    public void SetCutInSprites (bool didWin)
    {
        if (didWin)
        {
            playerCutinImage.sprite = playerWinCutinSprite;
            enemyCutinImage.sprite = enemyLoseCutinSprite;
        }
        else
        {
            playerCutinImage.sprite = playerLoseCutinSprite;
            enemyCutinImage.sprite = enemyWinCutinSprite;
        }
    }
}
