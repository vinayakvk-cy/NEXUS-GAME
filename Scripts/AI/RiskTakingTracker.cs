using UnityEngine;

public class RiskTakingTracker : MonoBehaviour
{
    [Header("Risk Taking")]
    [Range(0f, 100f)]
    [SerializeField] private float riskTaking;

    [SerializeField] private float attacksForMaximumRisk = 30f;

    public float RiskTaking => riskTaking;

    public void UpdateRisk(PlayerProfile profile)
    {
        if (profile == null)
            return;

        float attackRatio =
            profile.TotalAttacks / attacksForMaximumRisk;

        riskTaking = Mathf.Clamp(
            attackRatio * 100f,
            0f,
            100f
        );
    }

    public string GetRiskLevel()
    {
        if (riskTaking < 25f)
            return "Low";

        if (riskTaking < 60f)
            return "Medium";

        return "High";
    }

    public void PrintAnalysis()
    {
        Debug.Log(
            $"RISK TAKING: {riskTaking:F1}% " +
            $"({GetRiskLevel()})"
        );
    }
}