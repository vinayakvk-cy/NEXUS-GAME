using UnityEngine;

public class ExplorationTracker : MonoBehaviour
{
    [Header("Exploration")]
    [Range(0f, 100f)]
    [SerializeField] private float exploration;

    [SerializeField] private float distanceForMaximumExploration = 50f;

    private Vector3 lastPosition;
    private float totalDistance;

    public float Exploration => exploration;

    private void Start()
    {
        lastPosition = transform.position;
    }

    private void Update()
    {
        float distanceMoved =
            Vector3.Distance(transform.position, lastPosition);

        totalDistance += distanceMoved;

        lastPosition = transform.position;

        exploration = Mathf.Clamp(
            (totalDistance / distanceForMaximumExploration) * 100f,
            0f,
            100f
        );
    }

    public string GetExplorationLevel()
    {
        if (exploration < 25f)
            return "Low";

        if (exploration < 60f)
            return "Medium";

        return "High";
    }

    public void PrintAnalysis()
    {
        Debug.Log(
            $"EXPLORATION: {exploration:F1}% " +
            $"({GetExplorationLevel()})"
        );
    }
}