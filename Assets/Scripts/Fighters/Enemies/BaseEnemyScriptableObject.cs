using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObjects/Enemy Scriptable Object")]
public class BaseEnemyScriptableObject : ScriptableObject
{
    public string enemyName;
    public int maxEnemyHp;
    public int baseDmg;
    public Sprite[] sprites;
}
