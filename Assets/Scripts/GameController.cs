using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class GameController : MonoBehaviour
{
    public enum Phase {INITIALIZE, PLAYER_TURN, ENEMY_TURN, CONCLUDE};
    public Phase currentPhase;

    public int turnCount;

    public PlayerFighter player;
    public BaseEnemy enemy;
    public List<BaseEnemyScriptableObject> enemyPool;

    public List<SpellCard> cards;

    public UnityAction<int> OnEnemyGetHurt;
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
        turnCount = 1;
        // TODO: reset all other necessary variables

        // TODO: make a proper selection from the pool instead of complete random
        if(enemy == null)
        {
            enemy = new BaseEnemy(enemyPool[0]);
        }
        else
        {
            enemy = new BaseEnemy(enemyPool[Random.Range(1, enemyPool.Count)]);
        }
        
        VisualController.Instance.InitializeEnemyVisuals(enemy.baseObject.sprites);
        VisualController.Instance.EnableHealthBar();
        
        Debug.Log("initialization complete");

        return ChangePhase(Phase.PLAYER_TURN);
    }

    public IEnumerator PlayerTurn()
    {
        Debug.Log("PLAYER TURN");

        yield return new WaitForSeconds(0.5f);  // wait for turn count anim

        if (turnCount > 1)
        {
            Debug.Log("Turn " + turnCount);
            VisualController.Instance.CreateCard(new AddCard(Random.Range(1, 2)));  // TODO: add decks and drawing
            VisualController.Instance.CreateCard(new SubstractCard(Random.Range(2, 5)));
            VisualController.Instance.CreateCard(new MultiplyCard(Random.Range(1, 2)));
        }
        turnCount++;

        yield return new WaitForSeconds(0.5f);  // wait for card draw anim
        VisualController.Instance.UpdateSelectableCardText();
    }

    public IEnumerator EnemyTurn()
    {
        Debug.Log("ENEMY TURN");

        bool didSurvive = player.GetHurt(enemy.baseDmg);
        OnPlayerGetHurt.Invoke();  // for visuals

        if (!didSurvive)
        {
            VisualController.Instance.SetCutInSprites(didWin:false);
            VisualController.Instance.cinemaCanvas.SetActive(true);
            VisualController.Instance.cutinAnimator.SetBool("IsOver", false);
            yield return new WaitForSecondsRealtime(3f);  // wait for cut-in
            VisualController.Instance.cutinAnimator.SetBool("IsOver", true);
            VisualController.Instance.overkillAnimator.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(0.1f);  // wait for cut-in wrap up
            VisualController.Instance.overkillAnimator.Play("Imp1 Intro");
            yield return new WaitForSecondsRealtime(2f);
            VisualController.Instance.overkillAnimator.Play("Imp1 Stab");
            yield return new WaitForSecondsRealtime(5f); 
            VisualController.Instance.overkillAnimator.gameObject.SetActive(false);
            VisualController.Instance.cinemaCanvas.SetActive(false);
            yield return new WaitForSecondsRealtime(0.2f); 
            
            yield return ChangePhase(Phase.CONCLUDE, didWin: false);
        }
        else 
        {
            VisualController.Instance.enemyAnimator.SetBool("IsAttack", true);
            yield return new WaitForSeconds(0.65f);  // wait for anim
            VisualController.Instance.playerAnimator.SetBool("IsHurt", true);
            yield return new WaitForSeconds(0.4f);  // wait for anim
            VisualController.Instance.playerAnimator.SetBool("IsHurt", false);
            VisualController.Instance.enemyAnimator.SetBool("IsAttack", false);
            Debug.Log("You lost cards!");

            yield return ChangePhase(Phase.PLAYER_TURN);
        }
    }

    public IEnumerator Conclude(bool didWin)
    {
        if (didWin)
        {
            Debug.Log("YOU KILLED THE ENEMY");
            // TODO: update anything we need to keep track of like overkill amount and whatever it affects, enemy kill count etc.
            yield return ChangePhase(Phase.INITIALIZE);
        }
        else
        {
            Debug.Log("YOU GOT OWNEDDDD");
            yield return null;
        }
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
            VisualController.Instance.DisableSubmitButton();
            VisualController.Instance.EnableAllCardButtons();

            int damage = CalculateTotalCardDamage(removeCards: true);
            bool didSurvive = enemy.GetHurt(damage);
            
            VisualController.Instance.selectedCards.Clear();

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
                
                // TODO: make a separate controller script for animations
                VisualController.Instance.SetCutInSprites(didWin:true);
                VisualController.Instance.cinemaCanvas.SetActive(true);
                VisualController.Instance.cutinAnimator.SetBool("IsOver", false);
                yield return new WaitForSecondsRealtime(3f);  // wait for cut-in
                VisualController.Instance.cutinAnimator.SetBool("IsOver", true);
                VisualController.Instance.overkillAnimator.gameObject.SetActive(true);
                yield return new WaitForSecondsRealtime(0.1f);  // wait for cut-in wrap up
                VisualController.Instance.overkillAnimator.Play("Lightning Intro");
                yield return new WaitForSecondsRealtime(1.2f);
                VisualController.Instance.overkillAnimator.Play("Lightning Action");
                yield return new WaitForSecondsRealtime(3.5f); 
                VisualController.Instance.overkillAnimator.gameObject.SetActive(false);
                VisualController.Instance.cinemaCanvas.SetActive(false);
                yield return new WaitForSecondsRealtime(0.2f); 

                OnEnemyGetHurt.Invoke(damage);  // for healthbar visuals
                VisualController.Instance.enemyAnimator.SetBool("IsHurt", true);  // TODO: replace with dead animation or wipe out sprite

                yield return new WaitForSecondsRealtime(2f); 

                VisualController.Instance.enemyAnimator.SetBool("IsHurt", false);
                VisualController.Instance.DisableHealthBar();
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
                OnEnemyGetHurt.Invoke(damage);  // for healthbar visuals
                yield return new WaitForSecondsRealtime(0.4f);  // wait for anim
                VisualController.Instance.enemyAnimator.SetBool("IsHurt", false);
                VisualController.Instance.playerAnimator.SetBool("IsAttack", false);
                yield return new WaitForSecondsRealtime(0.5f);  // wait for text anim to finish
                VisualController.Instance.DisableDamageText();

                yield return ChangePhase(Phase.ENEMY_TURN);
            }
        }
    }

    public int CalculateTotalCardDamage(bool removeCards = true)
    {
        int currentDamage = player.baseDmg;
        foreach (SpellCard card in VisualController.Instance.selectedCards)
        {
            currentDamage = card.ProcessCard(currentDamage);
            if (removeCards) 
            {
                VisualController.Instance.RemoveCard(card); 
            }
        }

        return currentDamage;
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
