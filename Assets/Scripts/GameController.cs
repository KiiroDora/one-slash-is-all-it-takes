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

    public List<SpellCard> cards;
    public int maxHandsize = 5;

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
        cards = new();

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
        player = new PlayerFighter(baseDmg:1);
        enemy = new BaseEnemy(maxEnemyHp:5, baseDmg:1);

        VisualController.Instance.InitializeCardsInHand();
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
            VisualController.Instance.CreateCard(new AddCard(Random.Range(2, 5)));  // TODO: add decks and drawing
            VisualController.Instance.CreateCard(new SubstractCard(Random.Range(2, 5)));
            VisualController.Instance.CreateCard(new MultiplyCard(Random.Range(1, 2)));
        }
        turnCount++;

        // TODO: Visuals -> update base dmg and enemy hp
    }

    public IEnumerator EnemyTurn()
    {
        Debug.Log("ENEMY TURN");

        yield return new WaitForSeconds(0.5f);  // wait for anim

        bool result = player.GetHurt(enemy.baseDmg);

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

    public IEnumerator SubmitCards()
    {
        if (VisualController.Instance.selectedCards.Count != VisualController.Instance.maxSelectableCards) 
        { 
            Debug.Log("Not Enough Cards Selected.");
            yield return null;
        }

        else 
        {
            yield return new WaitForSecondsRealtime(0.5f);  // wait for anim

            int currentDamage = player.baseDmg;
            foreach (SpellCard card in VisualController.Instance.selectedCards)
            {
                currentDamage = card.ProcessCard(currentDamage);
                VisualController.Instance.RemoveCard(card);
            }

            VisualController.Instance.selectedCards.Clear();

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

    public void SnitchCards()  // debug function to see if card gameobject and card list is synced
    {
        Debug.Log("Current Hand:\n");
        foreach (SpellCard card in cards)
        {
            Debug.Log("- " + card.cardType + " " + card.powerLevel);
        }
    }
}
