public class BaseEnemy : BaseFighter
{
    public string enemyName;
    public int enemyHp;
    public int maxEnemyHp;

    public override bool GetHurt(int dmg)
    {
        enemyHp -= dmg;
        return enemyHp > 0;
    }

    public BaseEnemy(string enemyName, int maxEnemyHp, int baseDmg)
    {
        this.enemyName = enemyName;
        this.maxEnemyHp = maxEnemyHp;
        enemyHp = maxEnemyHp;
        this.baseDmg = baseDmg;
    }
}
