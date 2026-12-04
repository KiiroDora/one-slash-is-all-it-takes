using System.Collections.Generic;

public class PlayerFighter : BaseFighter
{
    public List<SpellCard> cards;
    public int maxHandsize = 5;

    public override bool GetHurt(int dmg)
    {
        if (cards.Count < dmg)  // if player has less cards than dmg, gameover
        {
            return false;
        }

        else  // remove last <dmg> cards from play
        {
            VisualController.Instance.RemoveCardsRange(cards.Count-dmg, cards.Count);
            return true;
        }
    }

    public PlayerFighter(List<SpellCard> cards, int maxHandsize, int baseDmg)
    {
        this.cards = cards;
        this.maxHandsize = maxHandsize;
        this.baseDmg = baseDmg;
    }
}
