using TMPro;
using UnityEngine;

public class RolledNumberscS : MonoBehaviour
{
    DiceRollScript diceRollScript;
    [SerializeField]
    TMP_Text rolledNumberText;
    
    void Awake()
    {
        diceRollScript = FindFirstObjectByType<DiceRollScript>();
    }

    void Update()
    {
        if (diceRollScript != null && rolledNumberText != null)
        {
            if (diceRollScript.isLanded)
                rolledNumberText.text = diceRollScript.diceFaceNumb;
            else
                rolledNumberText.text = "?";
        }
        else
            Debug.LogWarning("RollerNumberScript: DiceRollScript or rolledNumbertext is not assigned");
    }
}
