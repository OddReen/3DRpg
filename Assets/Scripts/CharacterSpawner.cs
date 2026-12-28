using UnityEngine;
using UnityEngine.AI;

public class CharacterSpawner : MonoBehaviour
{
    [Header("NPC Settings")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private int spawnAmount = 5;

    [Header("Spawn Area")]
    [SerializeField] private float spawnRadius = 10f;
    [SerializeField] private int maxAttempts = 30;
    [SerializeField] private float navMeshSearchDistance = 5f;

    [Header("Visual")]
    [SerializeField] private Color gizmoColor = Color.green;

    public void SpawnNPCs()
    {
        if (npcPrefab == null)
        {
            Debug.LogError("NPC Prefab is missing!", this);
            return;
        }

        for (int i = 0; i < spawnAmount; i++)
        {
            SpawnNPC();
        }
    }

    private void SpawnNPC()
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 randomPosition = transform.position + Random.insideUnitSphere * spawnRadius;

            if (NavMesh.SamplePosition(randomPosition, out NavMeshHit hit, navMeshSearchDistance, NavMesh.AllAreas))
            {
                Instantiate(npcPrefab, hit.position, Quaternion.identity);
                return;
            }
        }

        Debug.LogWarning("Failed to find a valid NavMesh position for NPC spawn.", this);
    }

    public GameObject SpawnPlayer()
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            Vector3 randomPosition = transform.position + Random.insideUnitSphere * spawnRadius;

            if (NavMesh.SamplePosition(randomPosition, out NavMeshHit hit, navMeshSearchDistance, NavMesh.AllAreas))
            {
                return Instantiate(playerPrefab, hit.position, Quaternion.identity);
            }
        }

        Debug.LogWarning("Failed to find a valid NavMesh position for NPC spawn.", this);
        return null;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}
