using System.Collections.Generic;

[System.Serializable]
public class Save
{
    public List<Skill> skills = new List<Skill>();
    public List<Item> items = new List<Item>();
    public float dayMoney;
    public float nightMoney;
    public int currentDay;
}
