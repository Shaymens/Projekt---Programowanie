using UnityEngine;
using System.Collections.Generic;

public class Weapon : MonoBehaviour
{
    public int weaponLevel;
    public List<WeaponStats> stats;
    public Sprite weaponImage;

    public void LevelUp()
    {
        if (weaponLevel < stats.Count - 1)
        {
            weaponLevel++;
        }
    }

}

[System.Serializable]
public class WeaponStats
{
    public float cooldown;
    public float damage;
    public float range;
    public float duration;
    public float speed;
    public string description;
}
