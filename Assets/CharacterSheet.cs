using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{

    //character stats for use in editor

    [Header("Character Stats")]
    [SerializeField] string characterName;
    [SerializeField] int proficiencyBonus;
    [SerializeField] bool finesseWeapon;
    [SerializeField][Range(-5, 5)] int strengthModifier;
    [SerializeField][Range(-5, 5)] int dexterityModifier;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        int hitModifier = CalculateHitModifier();
        // output hit modifier
        Debug.Log(characterName + "'s hit modifier is " + FormatModifier(hitModifier));


        //random enemy action and random roll of dice
        int enemyAC = Random.Range(10, 21);
        int d20Roll = Random.Range(1, 21);

        // roll damage calculation with modifier
        int totalAttackRoll = d20Roll + hitModifier;

        Debug.Log("Enemy AC is " + enemyAC);
        Debug.Log(characterName + " rolled a " + d20Roll);


        // checks if the attack hits or misses based on wether the roll is higher or lower than enemy
        if (totalAttackRoll >= enemyAC)
        {
            Debug.Log("Enemy is hit!");
        }
        else
        {
            Debug.Log("Attack misses!");
        }
    }

        // hit modifier calculations
        int CalculateHitModifier()
        {
            int baseModifier;
            //picks dex or str because its a finesse weapon (uses the higher stat)
            if (finesseWeapon)
            {
                if (strengthModifier > dexterityModifier)
                {
                    baseModifier = strengthModifier;
                }
                else
                {
                    baseModifier = dexterityModifier;
                }
            }
            //if not using a finesse weapon use str stat by default
            else
            {
                
                baseModifier = strengthModifier;
            }
            return baseModifier + proficiencyBonus;
        }

        // formats the + or - to the hit modifier output to display if the modifier affects positively or negatively
        string FormatModifier(int modifier)
        {
            if (modifier > 0)
            {
                return "+" + modifier;
            }
            else
            {
                return modifier.ToString();
            }
        }

    // Update is called once per frame
    void Update()
    {
        

    }
}
