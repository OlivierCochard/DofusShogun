using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UiManager : MonoBehaviour
{
    public Slider sliderHealth;
    public Slider sliderPa;

    public TextMeshProUGUI textHealth;
    public TextMeshProUGUI textPa;
    public TextMeshProUGUI textGold;
    public TextMeshProUGUI textEvolutionHealth;
    public TextMeshProUGUI textEvolutionPa;
    public TextMeshProUGUI textEvolutionGold;
    public Transform[] weaponTransforms;
    public float castEvolutionDuration;

    public TextMeshProUGUI titlePopup;
    public TextMeshProUGUI textPopup;

    public GameObject weaponInfo;
    public TextMeshProUGUI textNickname;
    public TextMeshProUGUI textCost;
    public TextMeshProUGUI textRange;
    public TextMeshProUGUI textDamage;
    public Image[] directionImages;

    public Vector2Int weaponTextYPosition;
    public RawImage[] weaponFill;
    public Image[] weaponImage;
    public TextMeshProUGUI[] weaponText;
    public Color notReadyColor;
    public Color readyColor;
    public Color notDirectionNotReadyColor;

    public TextMeshProUGUI textLevelManager;



    public TextMeshProUGUI textUpgradeTitle;
    public TextMeshProUGUI textUpgradeVariable;
    public GameObject upgradeUI;

    public void LevelManagerRefresh(LevelManager levelManager){
        //LEVEL
        int levelAmount = levelManager.GetLevelAmount();
        int levelIndex = levelManager.GetLevelIndex() + 1;

        //MAP
        int mapAmount = levelManager.GetMapAmount();
        int mapNumber = levelManager.GetMapIndex() + 1;

        //WAVE
        int waveAmount = levelManager.GetWaveAmount();
        int waveNumber = levelManager.GetWaveIndex() + 1;
        if (waveNumber == 0) waveNumber = waveAmount;

        textLevelManager.text = "world " + levelIndex + "/" + levelAmount + "\nroom " + mapNumber + "/" + mapAmount + "\nwave " + waveNumber + "/" + waveAmount;
    }

    public void CastUpgrade(){
        CastUpgrade(null);
    }
    public void CastUpgrade(UpgradeData upgradeData){
        upgradeUI.SetActive(false);
        if (upgradeData == null) return;
        upgradeUI.SetActive(true);
        textUpgradeTitle.text = upgradeData.type + " upgrade";
        textUpgradeVariable.text = upgradeData.variable + " [" + upgradeData.valueRange.x + ", " + upgradeData.valueRange.y + "]";
    }

    public void HealthRefresh(EntityStats entityStats){
        int healthMax = entityStats.GetHealthMax();
        int health = entityStats.GetHealth();

        sliderHealth.maxValue = healthMax;
        sliderHealth.value = health;

        textHealth.text = " " + health + "/" + healthMax;
    }
    public void PaRefresh(EntityStats entityStats){
        int paMax = entityStats.GetPaMax();
        int pa = entityStats.GetPa();

        sliderPa.maxValue = paMax;
        sliderPa.value = pa;

        textPa.text = " " + pa + "/" + paMax;
    }
    public void GoldRefresh(EntityStats entityStats){
        textGold.text = " " + entityStats.GetGold();
    }

    public void CastHealthEvolution(int value){
        if (textEvolutionHealth.text != ""){
            value += int.Parse(textEvolutionHealth.text);
        }

        string res = "+" + value;
        if (value < 0){
            res = "" + value;
        }
        else if (value == 0) return;

        textEvolutionHealth.text = res;
        CancelInvoke("HideHealthEvolution");
        Invoke("HideHealthEvolution", castEvolutionDuration);
    }
    void HideHealthEvolution(){
        textEvolutionHealth.text = "";
    }

    public void CastPaEvolution(int value){
        if (textEvolutionPa.text != ""){
            value += int.Parse(textEvolutionPa.text);
        }

        string res = "+" + value;
        if (value < 0){
            res = "" + value;
        }
        else if (value == 0) return;

        textEvolutionPa.text = res;
        CancelInvoke("HidePaEvolution");
        Invoke("HidePaEvolution", castEvolutionDuration);
    }
    void HidePaEvolution(){
        textEvolutionPa.text = "";
    }

    public void CastGoldEvolution(int value){
        if (textEvolutionGold.text != ""){
            value += int.Parse(textEvolutionGold.text);
        }

        string res = "+" + value;
        if (value < 0){
            res = "" + value;
        }
        else if (value == 0) return;

        textEvolutionGold.text = res;
        CancelInvoke("HideGoldEvolution");
        Invoke("HideGoldEvolution", castEvolutionDuration);
    }
    void HideGoldEvolution(){
        textEvolutionGold.text = "";
    }

    public void WeaponRefresh(Weapons weapons){
        for (int i = 0; i <= 2; i++){
            weaponImage[i].color = Color.clear;
            weaponFill[i].color = notReadyColor;
            Weapon weapon = weapons.GetWeapon(i);

            //TEXT
            weaponText[i].text = "";
            if (weapon == null) continue;
            weaponText[i].text = weapon.GetRemainingUsage() + "/" + weapon.GetMaxUsage();

            //afficher si pas assez de pa ???
            
            //SPRITE
            bool isReady = weapon.GetIsReady();
            Sprite sprite = weapon.GetWeaponData().sprite;
            if (sprite != null){
                if (isReady) weaponImage[i].color = Color.white;
                else weaponImage[i].color = notDirectionNotReadyColor;
                weaponImage[i].sprite = sprite;
            }
            
            //BACKGROUND
            if (isReady){
                weaponFill[i].color = readyColor;
            }
        }
    }
    public void ResetWeaponLogo(Weapons weapons){
        for (int i = 0; i <= 2; i++){
            Weapon weapon = weapons.GetWeapon(i);
            if (weapon == null) continue;

            RectTransform rectTransform = weaponText[i].GetComponent<RectTransform>();
            Vector2 anchoredPos = rectTransform.anchoredPosition;
            
            anchoredPos.y = weaponTextYPosition.x;
            weaponImage[i].sprite = weapon.GetWeaponData().sprite;
            if (weapon.GetIsReady()) weaponImage[i].color = Color.white;
            else weaponImage[i].color = notDirectionNotReadyColor;

            rectTransform.anchoredPosition = anchoredPos;
        }
    }
    void HideWeaponLogo(Weapons weapons, int index){
        ResetWeaponLogo(weapons);

        Weapon weapon = weapons.GetWeapon(index);
        if (weapon == null) return;;

        RectTransform rectTransform = weaponText[index].GetComponent<RectTransform>();
        Vector2 anchoredPos = rectTransform.anchoredPosition;
        
        anchoredPos.y = weaponTextYPosition.y;
        weaponImage[index].color = Color.clear;
        weaponImage[index].sprite = null;

        rectTransform.anchoredPosition = anchoredPos;
    }

    public void ModifyPopup(){ ModifyPopup("", ""); }
    public void ModifyPopup(string title, string text){
        titlePopup.text = title;
        textPopup.text = text;
    }

    public void WeaponInfo(){
        WeaponInfo(null, null, -1);
    }
    public void WeaponInfo(Weapons weapons, Weapon weapon, int index){
        if (weapon == null){
            weaponInfo.SetActive(false);
            return;
        }
        weaponInfo.SetActive(true);

        //TEXTES
        textNickname.text = weapon.GetWeaponData().name;
        textCost.text = weapon.GetPa() + "";

        Vector2Int damage = weapon.GetDamage();
        textDamage.text = damage.x + "-" + damage.y;
        if (damage.x == damage.y) textDamage.text = damage.x + "";

        Vector2Int range = weapon.GetRange();
        textRange.text = range.x + "-" + range.y;
        if (range.x == range.y) textRange.text = range.x + "";

        //DIRECTIONS
        bool isReady = weapon.GetIsReady();
        List<Vector2Int> directions = weapon.GetDirections();
        foreach (Image directionImage in directionImages){
            if (isReady) directionImage.color = notReadyColor;
            else directionImage.color = notDirectionNotReadyColor;
        }
        List<Vector2Int> tmp = new List<Vector2Int>(){
            new Vector2Int(-1, 1),
            new Vector2Int(0, 1),
            new Vector2Int(1, 1),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 0),
            new Vector2Int(1, 0),
            new Vector2Int(-1, -1),
            new Vector2Int(0, -1),
            new Vector2Int(1, -1),
        };
        for (int i = 0; i < tmp.Count; i++){
            if (directions.Contains(tmp[i]) && isReady == false) directionImages[i].color = readyColor;
            else if (directions.Contains(tmp[i]) && isReady) directionImages[i].color = Color.white;
        }
        weaponInfo.transform.position = new Vector3(weaponTransforms[index].position.x, weaponInfo.transform.position.y);

        //LOGO
        HideWeaponLogo(weapons, index);
    }
}
