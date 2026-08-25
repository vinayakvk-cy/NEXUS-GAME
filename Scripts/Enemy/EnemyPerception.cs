using UnityEngine;

public class EnemyPerception : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;

    public bool PlayerDetected { get; private set; }

    public float DistanceToPlayer { get; private set; }

    private void Update()
    {
        if (player == null)
        {
            PlayerDetected = false;
            return;
        }

        DistanceToPlayer = Vector3.Distance(
            transform.position,
            player.position
        );

        PlayerDetected =
            DistanceToPlayer <= detectionRange;
    }

    public bool IsPlayerDetected()
    {
        return PlayerDetected;
    }

    public float GetDistanceToPlayer()
    {
        return DistanceToPlayer;
    }
    public Transform GetPlayer()
    {
        return player;
    }

}
