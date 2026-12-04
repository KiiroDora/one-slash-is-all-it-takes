public class BaseEnemy : BaseFighter
{
    public int enemyHp;
    public int maxEnemyHp;

    public override bool GetHurt(int dmg)
    {
        if (enemyHp <= dmg)  // if dmg is higher than or equal to enemyHp, player wins
        {
            return false;
        }
        
        else
        {
            enemyHp -= dmg;
            return true;
        }
    }

    public BaseEnemy(int maxEnemyHp, int baseDmg)
    {
        this.maxEnemyHp = maxEnemyHp;
        enemyHp = maxEnemyHp;
        this.baseDmg = baseDmg;
    }
}
