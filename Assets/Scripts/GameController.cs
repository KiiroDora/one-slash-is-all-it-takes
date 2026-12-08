using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    public enum Phase {INITIALIZE, PLAYER_TURN, ENEMY_TURN, CONCLUDE};
    private Phase currentPhase;

    int turnCount;

    public PlayerFighter player;
    public BaseEnemy enemy;

    public List<SpellCard> cards;

    public UnityEvent OnEnemyGetHurt = new();
    public UnityEvent OnPlayerGetHurt = new();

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
        cards = new();
        player = new PlayerFighter(baseDmg:1);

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
        VisualController.Instance.InitializeCardsInHand();

        enemy = new BaseEnemy(enemyName: "Imp", maxEnemyHp:5, baseDmg:1);
        // TODO: load new enemy visual when one dies
        VisualController.Instance.EnableHealthBar();
        
        Debug.Log("initialization complete");

        turnCount = 1;
        // TODO: reset all other necessary variables
        return ChangePhase(Phase.PLAYER_TURN);
    }

    public IEnumerator PlayerTurn()
    {
        Debug.Log("PLAYER TURN");

        yield return new WaitForSeconds(0.5f);  // wait for anim

        if (turnCount > 1)
        {
            Debug.Log("Turn " + turnCount);
            VisualController.Instance.CreateCard(new AddCard(Random.Range(10, 15)));  // TODO: add decks and drawing
            VisualController.Instance.CreateCard(new SubstractCard(Random.Range(2, 5)));
            VisualController.Instance.CreateCard(new MultiplyCard(Random.Range(1, 2)));
        }
        turnCount++;

        // TODO: Visuals -> update base dmg and enemy hp
    }

    public IEnumerator EnemyTurn()
    {
        Debug.Log("ENEMY TURN");

        VisualController.Instance.enemyAnimator.SetBool("IsAttack", true);
        yield return new WaitForSeconds(0.65f);  // wait for anim
        VisualController.Instance.playerAnimator.SetBool("IsHurt", true);
        yield return new WaitForSeconds(0.4f);  // wait for anim
        VisualController.Instance.playerAnimator.SetBool("IsHurt", false);
        VisualController.Instance.enemyAnimator.SetBool("IsAttack", false);

        bool result = player.GetHurt(enemy.baseDmg);
        OnPlayerGetHurt.Invoke();  // for visuals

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
        string winlose = didWin ? "WON" : "LOST";
        Debug.Log("YOU " + winlose);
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
            int currentDamage = player.baseDmg;
            foreach (SpellCard card in VisualController.Instance.selectedCards)
            {
                currentDamage = card.ProcessCard(currentDamage);
                VisualController.Instance.RemoveCard(card);
            }

            VisualController.Instance.selectedCards.Clear();

            bool didSurvive = enemy.GetHurt(currentDamage);
            OnEnemyGetHurt.Invoke();  // for visuals

            if (!didSurvive) 
            {
                if (enemy.enemyHp == 0)
                {
                    Debug.Log("Killed enemy (no overkill)");
                }
                else 
                {
                    Debug.Log("Overkill by: " + enemy.enemyHp);
                }
                
                yield return new WaitForSecondsRealtime(0.5f);  // wait for anim

                VisualController.Instance.RemoveAllCardsInHand();  // TODO: remove this once we get more enemies spawning after you kill one
                yield return ChangePhase(Phase.CONCLUDE, didWin: true);
            }
            else 
            {
                VisualController.Instance.playerAnimator.SetBool("IsAttack", true);
                yield return new WaitForSecondsRealtime(0.1f);  // wait for anim
                VisualController.Instance.spellAnimator.SetInteger("Fire", 1);
                yield return new WaitForSecondsRealtime(0.2f); 
                VisualController.Instance.spellAnimator.SetInteger("Fire", 0);
                VisualController.Instance.enemyAnimator.SetBool("IsHurt", true);
                yield return new WaitForSecondsRealtime(0.4f);  // wait for anim
                VisualController.Instance.enemyAnimator.SetBool("IsHurt", false);
                VisualController.Instance.playerAnimator.SetBool("IsAttack", false);
                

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
