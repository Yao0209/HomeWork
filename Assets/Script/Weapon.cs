using UnityEngine;
public class Weapon
{
    public string name;
    public string description;
    public Sprite image;

    public Weapon(string name, string description, Sprite image)
    {
        this.name = name;
        this.description = description;
        this.image = image;
    }

    public string GetName()
    {
        return name;
    }
}
