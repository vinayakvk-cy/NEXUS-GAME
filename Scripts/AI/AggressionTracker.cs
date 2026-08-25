using UnityEngine;

public class AggressionTracker : MonoBehaviour
{
    [Header("Aggression")]
    [Range(0f, 100f)]
    [SerializeField] private float aggression;

    [SerializeField] private float attacksForMaximumAggression = 20f;

    public float Aggression => aggression;

    public void UpdateAggression(PlayerProfile profile)
    {
        if (profile == null)
            return;

        float attackRatio =
            profile.TotalAttacks / attacksForMaximumAggression;

        aggression = Mathf.Clamp(
            attackRatio * 100f,
            0f,
            100f
        );
    }

    public string GetAggressionLevel()
    {
        if (aggression < 25f)
            return "Low";

        if (aggression < 60f)
            return "Medium";

        return "High";
    }

    public void PrintAnalysis()
    {
        Debug.Log(
            $"AGGRESSION: {aggression:F1}% " +
            $"({GetAggressionLevel()})"
        );
    }
}