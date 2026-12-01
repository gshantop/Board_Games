using TMPro;
using UnityEngine;

public class RolledNumberScript : MonoBehaviour
{
    DiceRollScript diceRollScript;
    [SerializeField]
    TMP_Text rolledNumberText;

    void Awake()
    {
        diceRollScript = FindFirstObjectByType<DiceRollScript>();

        if (diceRollScript == null || rolledNumberText == null)
            Debug.LogWarning("RolledNumberScript: DiceRollScript or rolledNumberText is not assigned");
    }

    void Update()
    {
        if (diceRollScript == null || rolledNumberText == null)
            return;

        if (diceRollScript.isLanded)
            rolledNumberText.text = diceRollScript.diceFaceNumb;
        else
            rolledNumberText.text = "?";
    }
}
