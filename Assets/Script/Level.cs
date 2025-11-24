using UnityEngine;
using UnityEngine.UI;


public class Level : MonoBehaviour
{
    public Sprite w1;
    public Sprite w2;
    public GameObject wprefab;

    public Weapon[] ws = new Weapon[2];
    public GameObject[] weapons = new GameObject[2];
    private int currentIndex = 0;
    public Text descriptionText; // 設定在Inspector 拖曳 UI的 Text 元件

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 初始化武器資料

        ws[0] = new Weapon("騎士之劍", "古代風格的短劍，擁有銀色劍身、金色的護手，以及包裹棕色皮革的握柄，是中世紀戰士所使用的武器。", w1);
        ws[1] = new Weapon("戰鬥斧", "古代風格的戰斧，擁有厚重的金屬斧刃與堅固的木製握柄，柄上纏繞著棕色皮革以增加握持穩定性，適合戰場上的近身作戰與破壞防具。", w2); ;
        CreateWeaponObject(ws[0], new Vector2(-2, 0));
        CreateWeaponObject(ws[1], new Vector2(-2, 0));
        currentIndex = 0;
        ToggleWeapon();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void CreateWeaponObject(Weapon weaponData, Vector2 position)
    {
        GameObject newWeapon = Instantiate(wprefab, position, Quaternion.identity);
        weapons[currentIndex] = newWeapon;
        WeaponView view = newWeapon.GetComponent<WeaponView>();
        view.SetWeapon(weaponData);

        Debug.Log("生成武器：" + weaponData.name);
        currentIndex++;
    }

    public void ToggleWeapon()
    {
        // 將目前的武器顯示
        weapons[currentIndex].SetActive(true);

        // 更新文字說明
        descriptionText.text = ws[currentIndex].description;

        // 切換到下一個武器（只有兩個時用 1 - currentIndex）
        currentIndex = 1 - currentIndex;

        weapons[currentIndex].SetActive(false);

    }
}
