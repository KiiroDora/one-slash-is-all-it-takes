using UnityEngine;

public class SubstractCard : SpellCard
{
    public SubstractCard(int powerLevel)
    {
        cardType = CardType.SUBSTRACT;

        this.powerLevel = powerLevel;
    }

    public override int ProcessCard(int currentDmg)
    {
        return currentDmg - powerLevel;
    }
}
