using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class EnemyCharacter : MonoBehaviour
{
    public string EnemyId { get; private set; }
    public bool IsBoss { get; private set; }
    public float Health { get; private set; }
    public bool IsDead { get; private set; }
    public int ExperienceReward { get; private set; }
    public int GoldReward { get; private set; }

    private PlayerCharacter player;
    private float maxHealth;
    private float damage;
    private float baseDamage;
    private float speed;
    private float baseSpeed;
    private float chaseRange;
    private float attackRange;
    private float attackCooldown;
    private bool enraged;
    private Vector3 spawnPosition;

    public void Initialize(PlayerCharacter target, string id, bool boss)
    {
        player = target;
        EnemyId = id;
        IsBoss = boss;
        spawnPosition = transform.position;
        attackCooldown = 0f;
        enraged = false;
        IsDead = false;

        if (boss)
        {
            maxHealth = 160f;
            damage = 18f;
            speed = 2.1f;
            chaseRange = 12f;
            attackRange = 2.4f;
            ExperienceReward = 150;
            GoldReward = 75;
        }
        else
        {
            maxHealth = 40f;
            damage = 8f;
            speed = 2.4f;
            chaseRange = 8f;
            attackRange = 1.8f;
            ExperienceReward = 25;
            GoldReward = 10;
        }

        Health = maxHealth;
        baseDamage = damage;
        baseSpeed = speed;
    }

    private void Update()
    {
        if (IsDead || player == null || player.IsDead)
        {
            return;
        }

        Vector3 offset = player.transform.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;
        attackCooldown = Mathf.Max(0f, attackCooldown - Time.deltaTime);

        if (distance <= chaseRange)
        {
            if (distance > attackRange * 0.8f)
            {
                Vector3 nextPosition = transform.position + offset.normalized * speed * Time.deltaTime;
                ClampPosition(ref nextPosition);
                transform.position = nextPosition;
            }
            else if (attackCooldown <= 0f)
            {
                player.TakeDamage(damage);
                attackCooldown = IsBoss ? 1.4f : 1.1f;
            }
        }
        else
        {
            Vector3 patrolTarget = spawnPosition + new Vector3(Mathf.Sin(Time.time * 0.7f + spawnPosition.x) * 2f, 0f, 0f);
            Vector3 patrolOffset = patrolTarget - transform.position;
            patrolOffset.y = 0f;

            if (patrolOffset.sqrMagnitude > 0.1f)
            {
                Vector3 nextPosition = transform.position + patrolOffset.normalized * speed * 0.35f * Time.deltaTime;
                ClampPosition(ref nextPosition);
                transform.position = nextPosition;
            }
        }
    }

    public bool TakeDamage(float amount)
    {
        if (IsDead)
        {
            return false;
        }

        Health = Mathf.Max(0f, Health - amount);

        if (IsBoss && !enraged && Health <= maxHealth * 0.5f)
        {
            enraged = true;
            speed *= 1.3f;
            damage *= 1.25f;
        }

        if (Health <= 0f)
        {
            IsDead = true;
            gameObject.SetActive(false);
            return true;
        }

        return false;
    }

    public void Restore(bool dead)
    {
        IsDead = dead;
        Health = dead ? 0f : maxHealth;
        attackCooldown = 0f;
        enraged = false;
        damage = baseDamage;
        speed = baseSpeed;
        gameObject.SetActive(!dead);
    }

    private void ClampPosition(ref Vector3 position)
    {
        position.x = Mathf.Clamp(position.x, -23f, 23f);
        position.z = Mathf.Clamp(position.z, -23f, 23f);
    }
}
