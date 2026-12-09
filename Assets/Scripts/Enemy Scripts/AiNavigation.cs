using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class AiNavigation : MonoBehaviour
{
    EnemySwarmManager _enemySwarmManager;
    [SerializeField] NavMeshAgent agent;
    [SerializeField] AiAttack aiAttack;
    Vector3 currentVelocity;
    GameObject player;
    [SerializeField] float trackingInterval = 2f;

    public void SetupEnemy(EnemySwarmManager enemySwarmManager)
    {
        _enemySwarmManager = enemySwarmManager;

        player = _enemySwarmManager.playerObject;
        aiAttack.ReferenceSwarmManager(_enemySwarmManager);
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

    public void ReactToDamage(float staggerDuration)
    {
        currentVelocity = agent.velocity;
        agent.velocity = Vector3.zero;

        Invoke(nameof(ResetVelocity), staggerDuration);
    }
    

    void ResetVelocity()
    {
        agent.velocity = currentVelocity;
    }


}
