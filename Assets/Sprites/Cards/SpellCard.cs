using UnityEngine;

public class SpellCard
{
    public enum CardType {NONE, ADD, SUBSTRACT, MULTIPLY, DIVIDE};
    public CardType cardType;
    public GameObject gameObject;
    public int powerLevel;
    public bool isSelected;
    
    public virtual int ProcessCard(int currentDmg)
    {
        return currentDmg * 1;
    }
}
