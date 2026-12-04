using UnityEngine;

public class DivideCard : SpellCard
{
    public DivideCard(int powerLevel)
    {
        cardType = CardType.DIVIDE;

        this.powerLevel = powerLevel;
    }

    public override int ProcessCard(int currentDmg)
    {
        return Mathf.FloorToInt(1f * currentDmg / powerLevel);
    }
}
