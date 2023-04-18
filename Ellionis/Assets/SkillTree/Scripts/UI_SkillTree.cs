

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

using CodeMonkey.Utils;
[DefaultExecutionOrder(1)]
public class UI_SkillTree : MonoBehaviour {
    private bool isUISkillTreeActive = false;

    [SerializeField] private Material skillLockedMaterial;
    [SerializeField] private Material skillUnlockableMaterial;
   // [SerializeField] private SkillUnlockPath[] skillUnlockPathArray;
    [SerializeField] private Sprite lineSprite;
    [SerializeField] private Sprite lineGlowSprite;

    private PlayerSkills playerSkills;
    private List<SkillButton> skillButtonList;
    private TMPro.TextMeshProUGUI skillPointsText;

    private void Awake()
    {
        transform.Find("Dash").GetComponent<Button_UI>().ClickFunc = () =>
        {
            Debug.Log("trouvé ");
            if (!playerSkills.TryUnlockSkill(PlayerSkills.SkillType.Dash))
            {
                Debug.Log("peux pas ");
            };
        };
        
        transform.Find("healthMax1Btn").GetComponent<Button_UI>().ClickFunc = () =>
        {
            playerSkills.TryUnlockSkill(PlayerSkills.SkillType.HealthMax_1);
        };

        transform.Find("healthMax2Btn").GetComponent<Button_UI>().ClickFunc = () =>
        {
            playerSkills.TryUnlockSkill(PlayerSkills.SkillType.HealthMax_2);
        };

        transform.Find("moveSpeed1Btn").GetComponent<Button_UI>().ClickFunc = () =>
        {
            Debug.Log("speed1");
            playerSkills.TryUnlockSkill(PlayerSkills.SkillType.MoveSpeed_1);
        };

        transform.Find("moveSpeed2Btn").GetComponent<Button_UI>().ClickFunc = () =>
        {
            if (!playerSkills.TryUnlockSkill(PlayerSkills.SkillType.MoveSpeed_2))
            {
                Debug.Log("peux ppas ");
            };
        };
    }
    private void Start()
    {
        PlayerSkills.OnPlayerSkillsInitialized += SetPlayerSkills;
    }
    
    
//  skillPointsText = transform.Find("skillPointsText").GetComponent<TMPro.TextMeshProUGUI>();
    public void SetPlayerSkills(PlayerSkills playerSkills)
    {
        
        
        if (playerSkills == null) {
            Debug.LogWarning("Attempted to set null player skills!");
            return;
        }
        this.playerSkills = playerSkills;

        skillButtonList = new List<SkillButton>();
        skillButtonList.Add(new SkillButton(transform.Find("Dash"), playerSkills, PlayerSkills.SkillType.Dash,
            skillLockedMaterial, skillUnlockableMaterial));
        skillButtonList.Add(new SkillButton(transform.Find("explosion"), playerSkills, PlayerSkills.SkillType.Explosion,
            skillLockedMaterial, skillUnlockableMaterial));
        skillButtonList.Add(new SkillButton(transform.Find("moveSpeed1Btn"), playerSkills,
            PlayerSkills.SkillType.MoveSpeed_1, skillLockedMaterial, skillUnlockableMaterial));
        skillButtonList.Add(new SkillButton(transform.Find("moveSpeed2Btn"), playerSkills,
            PlayerSkills.SkillType.MoveSpeed_2, skillLockedMaterial, skillUnlockableMaterial));
        skillButtonList.Add(new SkillButton(transform.Find("healthMax1Btn"), playerSkills,
            PlayerSkills.SkillType.HealthMax_1, skillLockedMaterial, skillUnlockableMaterial));
        skillButtonList.Add(new SkillButton(transform.Find("healthMax2Btn"), playerSkills,
            PlayerSkills.SkillType.HealthMax_2, skillLockedMaterial, skillUnlockableMaterial));
        skillPointsText = transform.Find("skillPointsText").GetComponent<TMPro.TextMeshProUGUI>();
        
        playerSkills.OnSkillPointsChanged += PlayerSkills_OnSkillPointsChanged;
        UpdateSkillPoints();
    }

    
 // playerSkills.OnSkillUnlocked += PlayerSkills_OnSkillUnlocked;
  //playerSkills.OnSkillPointsChanged += PlayerSkills_OnSkillPointsChanged;

 // UpdateVisuals();
  //UpdateSkillPoints();



    private void PlayerSkills_OnSkillPointsChanged(object sender, System.EventArgs e) 
    {
    UpdateSkillPoints();
    }
    private void UpdateSkillPoints() 
    {
        skillPointsText.SetText(playerSkills.GetSkillPoints().ToString());
    }
/*
private void PlayerSkills_OnSkillUnlocked(object sender, PlayerSkills.OnSkillUnlockedEventArgs e) {
UpdateVisuals();
}



private void UpdateVisuals() {
foreach (SkillButton skillButton in skillButtonList) {
    skillButton.UpdateVisual();
}

// Darken all links
foreach (SkillUnlockPath skillUnlockPath in skillUnlockPathArray) {
    foreach (Image linkImage in skillUnlockPath.linkImageArray) {
        linkImage.color = new Color(.5f, .5f, .5f);
        linkImage.sprite = lineSprite;
    }
}

foreach (SkillUnlockPath skillUnlockPath in skillUnlockPathArray) {
    if (playerSkills.IsSkillUnlocked(skillUnlockPath.skillType) || playerSkills.CanUnlock(skillUnlockPath.skillType)) {
        // Skill unlocked or can be unlocked
        foreach (Image linkImage in skillUnlockPath.linkImageArray) {
            linkImage.color = Color.white;
            linkImage.sprite = lineGlowSprite;
        }
    }
}
}

/*
* Represents a single Skill Button
* */
    private class SkillButton
    {

        private Transform transform;
        private Image image;
        private Image backgroundImage;
        private PlayerSkills playerSkills;
        private PlayerSkills.SkillType skillType;
        private Material skillLockedMaterial;
        private Material skillUnlockableMaterial;

        public SkillButton(Transform transform, PlayerSkills playerSkills, PlayerSkills.SkillType skillType,
            Material skillLockedMaterial, Material skillUnlockableMaterial)
        {
            this.transform = transform;
            this.playerSkills = playerSkills;
            this.skillType = skillType;
            this.skillLockedMaterial = skillLockedMaterial;
            this.skillUnlockableMaterial = skillUnlockableMaterial;
            
            /*
            image = transform.Find("image").GetComponent<Image>();
            backgroundImage = transform.Find("background").GetComponent<Image>();

            transform.GetComponent<Button_UI>().ClickFunc = () => {
                if (!playerSkills.IsSkillUnlocked(skillType)) {
                    // Skill not yet unlocked
                    if (!playerSkills.TryUnlockSkill(skillType)) {
                      //  Tooltip_Warning.ShowTooltip_Static("Cannot unlock " + skillType + "!");
                    }
                }
            };
        }

        public void UpdateVisual() {
            if (playerSkills.IsSkillUnlocked(skillType)) {
                image.material = null;
                backgroundImage.material = null;
            } else {
                if (playerSkills.CanUnlock(skillType)) {
                    image.material = skillUnlockableMaterial;
                   // backgroundImage.color = UtilsClass.GetColorFromString("4B677D");
                    transform.GetComponent<Button_UI>().enabled = true;
                } else {
                    image.material = skillLockedMaterial;
                    backgroundImage.color = new Color(.3f, .3f, .3f);
                    transform.GetComponent<Button_UI>().enabled = false;
                }
            }
        }

    }


    [System.Serializable]
    public class SkillUnlockPath {
        public PlayerSkills.SkillType skillType;
        public Image[] linkImageArray;
    }
*/
        }
    }
}
