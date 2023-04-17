using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class testing : MonoBehaviour
{

    [SerializeField] private CharacterCore characterCore;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private UI_SkillTree uISkillTree;
    // Start is called before the first frame update
    void Start()
    {
        if (characterCore == null) {
            Debug.LogError("CharacterCore not set in inspector!");
        }

        if (playerController == null) {
            Debug.LogError("PlayerController not set in inspector!");
        }

        if (uISkillTree == null) 
        {
            Debug.LogError("UI_SkillTree not set in inspector!");
        }
    
    
        uISkillTree.SetPlayerSkills(characterCore.GetPlayerSkills());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
