using UnityEngine;

public class WeaponView : MonoBehaviour
{
    public Weapon weaponData;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetWeapon(Weapon weapon)
    {
        weaponData = weapon;
        if (spriteRenderer != null && weapon.image != null)
        {
            spriteRenderer.sprite = weapon.image;
        }
    }
}

