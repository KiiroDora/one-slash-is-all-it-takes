using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VisualController : MonoBehaviour
{
    public GameObject cardPrefab;
    public Transform playerHand;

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
        
    }

    public void CreateCard(SpellCard card)
    {
        GameObject cardObject = Instantiate(cardPrefab, playerHand);
        card.gameObject = cardObject;  // linking card class and gameobject in this way
        Button cardButton = cardObject.AddComponent<Button>();

        cardObject.GetComponentInChildren<TMP_Text>().text = card.cardType.ToString().Substring(0, 3).ToUpper() + " " + card.powerLevel;

        cardButton.onClick.AddListener( () => {
            if (!card.isSelected)
            {
                GameController.Instance.SelectCard(card);
            }
            else
            {
                GameController.Instance.DeselectCard(card);
            }
        });
    }

    public void CreateAllCardsInHand()
    {
        List<SpellCard> cards = new(GameController.Instance.player.cards);
        foreach (SpellCard card in cards)
        {
            CreateCard(card);
        }

        GameController.Instance.player.cards = cards;
    }

    public void RemoveCard(SpellCard card)
    {
        GameObject cardToRemove = card.gameObject;
        GameController.Instance.player.cards.Remove(card);
        Destroy(cardToRemove);
    }

    public void RemoveCardsRange(int startIndex, int endIndex)
    {
        List<SpellCard> cards = new(GameController.Instance.player.cards);
        
        for (int i = startIndex; i < endIndex; i++)
        {
            Debug.Log(cards[i] + "gitti");
            RemoveCard(cards[i]);
        }

        GameController.Instance.player.cards = cards;
    }

    public void RemoveAllCardsInHand()
    {
        List<SpellCard> cards = new(GameController.Instance.player.cards);
        foreach (SpellCard card in cards) 
        {
            RemoveCard(card);
        }

        GameController.Instance.player.cards = cards;
    }

    public void ResetCardsInHand()
    {
        RemoveAllCardsInHand();
        CreateAllCardsInHand();
    }
}
