using UnityEngine;

public class AdaptiveEnemy : MonoBehaviour
{
    [Header("AI")]
    [SerializeField] private BehaviorAnalyzer analyzer;

    [Header("Defense")]
    [Range(0f, 1f)]
    [SerializeField] private float normalBlockChance = 0.15f;

    [Range(0f, 1f)]
    [SerializeField] private float learnedBlockChance = 0.80f;

    [SerializeField] private int minimumAttacksToLearn = 5;

    private AttackDirection learnedDirection;

    private void Start()
    {
        if (analyzer == null)
        {
            analyzer =
                FindFirstObjectByType<BehaviorAnalyzer>();
        }
    }

    public void LearnPlayer()
    {
        if (analyzer == null)
        {
            Debug.LogWarning(
                "AdaptiveEnemy: BehaviorAnalyzer not found."
            );

            return;
        }

        PlayerProfile profile =
            analyzer.GetComponent<PlayerProfile>();

        if (profile == null)
        {
            Debug.LogWarning(
                "AdaptiveEnemy: PlayerProfile not found."
            );

            return;
        }

        if (profile.TotalAttacks < minimumAttacksToLearn)
        {
            Debug.Log(
                $"Not enough data. " +
                $"Need {minimumAttacksToLearn} attacks."
            );

            return;
        }

        learnedDirection =
            profile.GetPreferredAttack();

        Debug.Log(
            $"ENEMY LEARNED: " +
            $"{learnedDirection}"
        );
    }

    public bool ShouldBlock(
        AttackDirection incomingAttack)
    {
        if (analyzer == null)
            return false;

        PlayerProfile profile =
            analyzer.GetComponent<PlayerProfile>();

        if (profile == null)
            return false;

        if (profile.TotalAttacks < minimumAttacksToLearn)
        {
            return Random.value < normalBlockChance;
        }

        learnedDirection =
            profile.GetPreferredAttack();

        if (incomingAttack == learnedDirection)
        {
            return Random.value < learnedBlockChance;
        }

        return Random.value < normalBlockChance;
    }

    public void TestDefense(
        AttackDirection attack)
    {
        bool blocked = ShouldBlock(attack);

        if (blocked)
        {
            Debug.Log(
                $"🛡 ENEMY BLOCKED: {attack}"
            );
        }
        else
        {
            Debug.Log(
                $"💥 ENEMY DID NOT BLOCK: {attack}"
            );
        }
    }
}
