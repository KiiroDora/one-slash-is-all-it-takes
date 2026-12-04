using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    public enum Phase {INITIALIZE, PLAYER_TURN, ENEMY_TURN, CONCLUDE};
    private Phase currentPhase;

    int turnCount;

    public PlayerFighter player;
    public BaseEnemy enemy;

    public int maxSelectableCards = 3;
    public List<SpellCard> selectedCards;

    public static GameController Instance {get; private set;}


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
        turnCount = 0;
        selectedCards = new();

        StartCoroutine(ChangePhase(Phase.INITIALIZE));
    }

    public IEnumerator ChangePhase(Phase phase, bool didWin = false)
    {
        currentPhase = phase;

        switch(currentPhase)
        {
            case Phase.INITIALIZE:
                yield return Initialize();
                break;
            case Phase.PLAYER_TURN:
                yield return PlayerTurn();
                break;
            case Phase.ENEMY_TURN:
                yield return EnemyTurn();
                break;
            case Phase.CONCLUDE:
                yield return Conclude(didWin);
                break;
            default:
                Debug.Log("error");
                yield return null;
                break;
        }
    }

    public IEnumerator Initialize()
    {
        player = new PlayerFighter(cards:InitCards(), maxHandsize:5, baseDmg:1);
        enemy = new BaseEnemy(maxEnemyHp:5, baseDmg:2);

        VisualController.Instance.CreateAllCardsInHand();
        // TODO: create enemy and player visuals
        // TODO: create enemy HP bar
        Debug.Log("initialization complete");

        // TODO: reset all other necessary variables
        return ChangePhase(Phase.PLAYER_TURN);
    }

    public IEnumerator PlayerTurn()
    {
        Debug.Log("PLAYER TURN");

        yield return new WaitForSeconds(0.5f);  // wait for anim

        if (turnCount > 0)
        {
            Debug.Log("Turn " + turnCount);
            VisualController.Instance.CreateCard(new AddCard(5));  // TODO: add random drawing
            VisualController.Instance.CreateCard(new SubstractCard(2));
            VisualController.Instance.CreateCard(new AddCard(1));
        }
        turnCount++;

        VisualController.Instance.ResetCardsInHand();
        // TODO: Visuals -> update base dmg and enemy hp

        // return null;  // wait for card selection
    }

    public IEnumerator EnemyTurn()
    {
        Debug.Log("ENEMY TURN");

        yield return new WaitForSeconds(0.5f);  // wait for anim

        bool result = player.GetHurt(enemy.baseDmg);
        VisualController.Instance.ResetCardsInHand();

        if (!result)
        {
            yield return ChangePhase(Phase.CONCLUDE, didWin: false);
        }
        else 
        {
            Debug.Log("You lost cards!");
            yield return ChangePhase(Phase.PLAYER_TURN);
        }
    }

    public IEnumerator Conclude(bool didWin)
    {
        string winlose = didWin ? "win" : "lose";
        Debug.Log("OVERKILL " + winlose);
        return null;
    }
    
    List<SpellCard> InitCards()  // TODO: actually auto generate cards
    {
        return new List<SpellCard>
        {
            new AddCard(Random.Range(2, 5)),
            new AddCard(Random.Range(2, 5)),
            new MultiplyCard(Random.Range(1, 2)),
            new DivideCard(Random.Range(1, 2)),
            new SubstractCard(Random.Range(2, 5)),
        };
    }

    public IEnumerator SubmitCards()
    {
        if (selectedCards.Count != maxSelectableCards) 
        { 
            Debug.Log("Not Enough Cards Selected.");
            yield return null;
        }

        else 
        {
            yield return new WaitForSecondsRealtime(0.5f);  // wait for anim

            int currentDamage = player.baseDmg;
            foreach (SpellCard card in selectedCards)
            {
                currentDamage = card.ProcessCard(currentDamage);
                VisualController.Instance.RemoveCard(card);
            }

            selectedCards.Clear();

            if (!enemy.GetHurt(currentDamage))
            {
                int overkillAmount = currentDamage - enemy.enemyHp;
                Debug.Log("Overkill by: " + overkillAmount);

                yield return ChangePhase(Phase.CONCLUDE, didWin: true);
            }
            else 
            {
                yield return ChangePhase(Phase.ENEMY_TURN);
            }
        }
    }

    public void RunSubmitCards()
    {
        StartCoroutine(SubmitCards());
    }

    public void SelectCard(SpellCard card)
    {
        if (!player.cards.Contains(card))
        {
            Debug.Log("hangi kart amk");
            return;
        }

        if(selectedCards.Count < maxSelectableCards) 
        {
            selectedCards.Add(card);
            card.isSelected = true;
            Debug.Log("added " + card.cardType + ", POW " + card.powerLevel);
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
            Debug.Log("removed " + card.cardType + ", POW " + card.powerLevel);
        }
    }
}
