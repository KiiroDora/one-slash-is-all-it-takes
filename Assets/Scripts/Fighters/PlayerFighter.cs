public class PlayerFighter : BaseFighter
{

    public override bool GetHurt(int dmg)
    {
        if (GameController.Instance.cards.Count < dmg)  // if player has less cards than dmg, gameover
        {
            return false;
        }

        else  // remove last <dmg> cards from play
        {
            VisualController.Instance.RemoveCardsRange(GameController.Instance.cards.Count-dmg, GameController.Instance.cards.Count);
            return true;
        }
    }

    public PlayerFighter(int baseDmg)
    {
        this.baseDmg = baseDmg;
    }
}
