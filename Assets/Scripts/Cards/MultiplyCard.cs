using UnityEngine;

public class MultiplyCard : SpellCard
{
    public MultiplyCard(int powerLevel)
    {
        cardType = CardType.MULTIPLY;

        this.powerLevel = powerLevel;
    }

    public override int ProcessCard(int currentDmg)
    {
        return currentDmg * powerLevel;
    }
}
