using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AiNavigation : MonoBehaviour
{
    [SerializeField] EnemySwarmManager _enemySwarmManager;
    [SerializeField] NavMeshAgent agent;
    GameObject player;
    [SerializeField] float trackingInterval = 2f;

    public void SetupEnemy(EnemySwarmManager enemySwarmManager)
    {
        _enemySwarmManager = enemySwarmManager;

        player = _enemySwarmManager.playerObject;
        agent = GetComponent<NavMeshAgent>();
    }

    void OnEnable()
    {
        StartCoroutine(CheckPlayerPositionCoroutine());
    }

    IEnumerator CheckPlayerPositionCoroutine()
    {
        //Later add check for when alive
        while (gameObject.activeInHierarchy)
        {
            yield return new WaitForSeconds(trackingInterval);

            agent.SetDestination(player.transform.position);
        }
    }

}
