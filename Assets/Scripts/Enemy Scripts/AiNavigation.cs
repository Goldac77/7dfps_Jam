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
    [SerializeField] float turnSpeed = 360f;
    [SerializeField] float turnRange = 3f;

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

    void LateUpdate()
    {
        FacePlayer();
    }

    void FacePlayer()
    {
        if (player == null)
        {
            return;
        } 

        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0f;

        bool isClose = direction.magnitude <= turnRange;
        bool isStopped = agent.velocity.sqrMagnitude < 0.05f;
        bool shouldFace = isClose || isStopped;

        agent.updateRotation = !shouldFace;

        if (!shouldFace || direction.sqrMagnitude < 0.001f)
        {
            return;
        } 

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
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
