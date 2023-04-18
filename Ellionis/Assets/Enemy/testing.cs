using System.Collections;
using System.Collections.Generic;
using Character;
using UnityEngine;

public class testing : MonoBehaviour
{
    private bool isUISkillTreeVisible = false;
    [SerializeField] private CharacterCore characterCore;
    [SerializeField] private PlayerController playerController;
    private UI_SkillTree uISkillTree;
    // Start is called before the first frame update
    private bool isUISkillTreeSet = false;
    
    private IEnumerator Start()
    {
        yield return new WaitForEndOfFrame();

        // Wait until the player object is instantiated in the scene
        GameObject playerObject = null;
        while (playerObject == null)
        {
            playerObject = GameObject.FindGameObjectWithTag("Player");
            yield return null;
        }

        characterCore = playerObject.GetComponent<CharacterCore>();
        playerController = playerObject.GetComponent<PlayerController>();

        if (characterCore == null)
        {
            Debug.LogError("CharacterCore not found on player object!");
            yield break;
        }

        characterCore.PlayerConnected += OnPlayerConnected;
        uISkillTree = FindObjectOfType<UI_SkillTree>();
        if (uISkillTree == null)
        {
            Debug.LogError("UI_SkillTree not found in the scene!");
            yield break;
        }

        uISkillTree.SetPlayerSkills(characterCore.GetPlayerSkills());
    }
    private void OnPlayerConnected() {
        StartCoroutine(SetUpUI());
    }
    private IEnumerator SetUpUI() {
        if (playerController == null) {
            Debug.LogError("PlayerController not found on player object!");
            yield break;
        }

        while (!isUISkillTreeSet) {
            if (uISkillTree == null) {
                Debug.LogError("UI_SkillTree not set in inspector!");
                yield break;
            }
    
            if (characterCore.GetPlayerSkills() != null) {
                uISkillTree.SetPlayerSkills(characterCore.GetPlayerSkills());
                isUISkillTreeSet = true;
            } else {
                yield return null;
            }
        }
        uISkillTree.SetPlayerSkills(characterCore.GetPlayerSkills());
    
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (uISkillTree != null)
            {
                isUISkillTreeVisible = !isUISkillTreeVisible; // toggle visibility
                uISkillTree.gameObject.SetActive(isUISkillTreeVisible);
            }
            else
            {
                Debug.LogWarning("UI_SkillTree not found in the scene!");
            }
        }
    }
}
