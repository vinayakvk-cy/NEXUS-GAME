using UnityEngine;
using UnityEngine.InputSystem;

public class BehaviorAnalyzer : MonoBehaviour
{
    [SerializeField]
    private PlayerProfile playerProfile;

    [SerializeField]
    private AggressionTracker aggressionTracker;

    [SerializeField]
    private RiskTakingTracker riskTakingTracker;

    [SerializeField]
    private ExplorationTracker explorationTracker;

    private void OnEnable()
    {
        GameplayEventSystem.OnAttack += HandleAttack;
    }

    private void OnDisable()
    {
        GameplayEventSystem.OnAttack -= HandleAttack;
    }

    private void HandleAttack(AttackDirection direction)
    {
        if (playerProfile == null)
        {
            Debug.LogWarning(
                "BehaviorAnalyzer: PlayerProfile is missing."
            );

            return;
        }

        playerProfile.RegisterAttack(direction);

        if (aggressionTracker != null)
        {
            aggressionTracker.UpdateAggression(
                playerProfile
            );
        }

        if (riskTakingTracker != null)
        {
            riskTakingTracker.UpdateRisk(
                playerProfile
            );
        }
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            AnalyzePlayer();
        }
    }

    private void AnalyzePlayer()
    {
        if (playerProfile == null)
            return;

        Debug.Log("========== PLAYER ANALYSIS ==========");

        Debug.Log(
            $"Left: " +
            $"{playerProfile.GetLeftPercentage():F1}%"
        );

        Debug.Log(
            $"Right: " +
            $"{playerProfile.GetRightPercentage():F1}%"
        );

        Debug.Log(
            $"Center: " +
            $"{playerProfile.GetCenterPercentage():F1}%"
        );

        Debug.Log(
            $"Preferred Attack: " +
            $"{playerProfile.GetPreferredAttack()}"
        );

        if (aggressionTracker != null)
        {
            aggressionTracker.PrintAnalysis();
        }

        if (riskTakingTracker != null)
        {
            riskTakingTracker.PrintAnalysis();
        }

        if (explorationTracker != null)
        {
            explorationTracker.PrintAnalysis();
        }

        Debug.Log("====================================");
    }
}