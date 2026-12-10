using UnityEngine.Events;

public class BaseFighter
{
    public int baseDmg;
    public virtual bool GetHurt(int dmg)
    {
        return true;
    }

}
