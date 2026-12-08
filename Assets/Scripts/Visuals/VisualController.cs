using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VisualController : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform playerHand;

    public int maxSelectableCards = 3;
    public List<SpellCard> selectedCards;

    public Animator playerAnimator;
    public Animator enemyAnimator;
    public Animator spellAnimator;

    public GameObject healthBar;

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
    }

    public void ToggleHealthBar()
    {
        healthBar.SetActive(!healthBar.activeSelf);
    }

    public void EnableHealthBar()
    {
        healthBar.SetActive(true);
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

    public void CreateCard(SpellCard card)
    {
        GameController.Instance.cards.Add(card);
        GameObject cardObject = Instantiate(cardPrefab, playerHand);
        card.gameObject = cardObject;  // linking card class and gameobject in this way
        Button cardButton = cardObject.AddComponent<Button>();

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
        GameController.Instance.cards.Remove(card);
        Destroy(cardToRemove);
    }

    public void RemoveCardsRange(int startIndex, int endIndex)
    {
        List<SpellCard> cards = new(GameController.Instance.cards);
        
        for (int i = startIndex; i < endIndex; i++)
        {
            Debug.Log(cards[i] + "gitti");
            RemoveCard(cards[i]);
        }
    }

    public void RemoveAllCardsInHand()
    {
        List<SpellCard> cards = new(GameController.Instance.cards);
        foreach (SpellCard card in cards) 
        {
            RemoveCard(card);
        }
    }

    public void SelectCard(SpellCard card)
    {
        if (!GameController.Instance.cards.Contains(card))
        {
            Debug.Log("hangi kart amk");
            return;
        }

        if(selectedCards.Count < maxSelectableCards) 
        {
            selectedCards.Add(card);
            card.isSelected = true;
            card.gameObject.GetComponent<Button>().image.color = Color.red;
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
            selectedCards.Remove(card);
            card.isSelected = false;
            card.gameObject.GetComponent<Button>().image.color = Color.white;
        }
    }
}
