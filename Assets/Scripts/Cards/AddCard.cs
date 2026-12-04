
public class AddCard : SpellCard
{
    public AddCard(int powerLevel)
    {
        cardType = CardType.ADD;

        this.powerLevel = powerLevel;
    }

    public override int ProcessCard(int currentDmg)
    {
        return currentDmg + powerLevel;
    }
}
