using UnityEngine;

public sealed class PlayerCharacter : MonoBehaviour
{
    public HeroType Hero { get; private set; }
    public float Health { get; private set; }
    public bool IsDead { get; private set; }
    public bool InputEnabled { get; set; } = true;

    private float attackCooldown;

    public void Initialize(HeroType hero)
    {
        Hero = hero;
        Health = HeroDefinition.MaxHealth(hero);
        IsDead = false;
        InputEnabled = true;
        attackCooldown = 0f;
    }

    private void Update()
    {
        if (IsDead || !InputEnabled)
        {
            return;
        }

        attackCooldown = Mathf.Max(0f, attackCooldown - Time.deltaTime);

        float x = 0f;
        float z = 0f;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            x -= 1f;
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            x += 1f;
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            z += 1f;
        }

        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            z -= 1f;
        }

        Vector3 movement = new Vector3(x, 0f, z);

        if (movement.sqrMagnitude > 1f)
        {
            movement.Normalize();
        }

        Vector3 nextPosition = transform.position + movement * HeroDefinition.MoveSpeed(Hero) * Time.deltaTime;
        nextPosition.x = Mathf.Clamp(nextPosition.x, -17f, 17f);
        nextPosition.z = Mathf.Clamp(nextPosition.z, -17f, 17f);
        transform.position = nextPosition;

        if (Input.GetKeyDown(KeyCode.Space) && attackCooldown <= 0f)
        {
            Attack();
        }
    }

    private void Attack()
    {
        attackCooldown = HeroDefinition.AttackCooldown(Hero);
        Collider[] hits = Physics.OverlapSphere(transform.position, HeroDefinition.AttackRange(Hero));

        foreach (Collider hit in hits)
        {
            EnemyCharacter enemy = hit.GetComponentInParent<EnemyCharacter>();

            if (enemy != null)
            {
                enemy.TakeDamage(HeroDefinition.AttackDamage(Hero));
            }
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
        }
    }

    private void LateUpdate()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            return;
        }

        mainCamera.transform.position = transform.position + new Vector3(0f, 10f, -8f);
        mainCamera.transform.LookAt(transform.position);
    }
}
