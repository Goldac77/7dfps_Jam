using System.Collections;
using UnityEngine;

public class AiAttack : MonoBehaviour
{
    EnemySwarmManager enemySwarmManager;

    [Header("Projectile Settings")]
    [SerializeField] ParticleSystem projectileParticle;
    [SerializeField] float projectileVelocity;
    [SerializeField] float firingDuration;
    [SerializeField] float firingInterval;
    GameObject player;
    [SerializeField] LayerMask playerLayer;
    [SerializeField] LayerMask nonPlayerLayer;

    void OnValidate()
    {
        if (projectileParticle == null)
        {
            projectileParticle = GetComponentInChildren<ParticleSystem>();
        }

        //Updating projectile velocity in editor
        ParticleSystem.VelocityOverLifetimeModule particleVelocity = projectileParticle.velocityOverLifetime;
        particleVelocity.z = projectileVelocity;


        //Updating duration in editor
        projectileParticle.Stop();
        ParticleSystem.MainModule particleMain = projectileParticle.main;
        particleMain.duration = firingDuration;
    }

    void OnEnable()
    {
        StartCoroutine(AttackLoopCoroutine());
    }

    IEnumerator AttackLoopCoroutine()
    {
        yield return new WaitForSeconds(firingInterval);

        while (true)
        {
            yield return new WaitForSeconds(firingInterval);
            Attack();
        }
    }

    public void Attack()
    {
        //Projectile goes pew pew here
        //No raycasts here, we need actual physical projectiles so the player can dodge
        projectileParticle.Play();
    }

    public void ReferenceSwarmManager(EnemySwarmManager enemySwarmManagerReference)
    {
        enemySwarmManager = enemySwarmManagerReference;
        player = enemySwarmManager.playerObject;
    }
}
