public class PlayerFighter : BaseFighter
{

    public override bool GetHurt(int dmg)
    {
        if (GameController.Instance.handCards.Count < dmg)  // if player has less cards than dmg, gameover
        {
            return false;
        }

        else  // remove last <dmg> cards from play
        {
            VisualController.Instance.RemoveCardsRange(GameController.Instance.handCards.Count-dmg, GameController.Instance.handCards.Count);
            return true;
        }
    }

    public PlayerFighter(int baseDmg)
    {
        this.baseDmg = baseDmg;
    }
}
