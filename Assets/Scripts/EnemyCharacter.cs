using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class EnemyCharacter : MonoBehaviour
{
    public float Health { get; private set; }
    public bool IsDead { get; private set; }

    private PlayerCharacter player;
    private float attackCooldown;

    public void Initialize(PlayerCharacter target, float maxHealth)
    {
        player = target;
        Health = maxHealth;
        IsDead = false;
        attackCooldown = 0f;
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

        if (distance <= 8f && distance > 1.4f)
        {
            Vector3 nextPosition = transform.position + offset.normalized * 2.4f * Time.deltaTime;
            nextPosition.x = Mathf.Clamp(nextPosition.x, -17f, 17f);
            nextPosition.z = Mathf.Clamp(nextPosition.z, -17f, 17f);
            transform.position = nextPosition;
        }
        else if (distance <= 1.8f && attackCooldown <= 0f)
        {
            player.TakeDamage(8f);
            attackCooldown = 1.1f;
        }
    }

    public void TakeDamage(float amount)
    {
        if (IsDead)
        {
            return;
        }

        Health = Mathf.Max(0f, Health - amount);

        if (Health <= 0f)
        {
            IsDead = true;
            gameObject.SetActive(false);
        }
    }
}
