using UnityEngine;

public sealed class PlayerCharacter : MonoBehaviour
{
    public HeroType Hero { get; private set; }
    public float Health { get; private set; }
    public float MaxHealth { get; private set; }
    public float Stamina { get; private set; }
    public float MaxStamina { get; private set; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Gold { get; private set; }
    public int WeaponTier { get; private set; }
    public int ArmorTier { get; private set; }
    public int Potions { get; private set; }
    public int ArtifactClues { get; private set; }
    public bool IsDead { get; private set; }
    public bool InputEnabled { get; set; }
    public int ExperienceRequired { get { return 100 * Level; } }

    public event System.Action<int> LeveledUp;

    private float attackCooldown;
    private float specialCooldown;
    private float dodgeCooldown;
    private float dodgeTimer;
    private float invulnerabilityTimer;
    private float staminaRegenDelay;
    private bool isDodging;
    private Vector3 dodgeDirection;
    private Vector3 lastMovement = Vector3.forward;

    public void Initialize(HeroType hero)
    {
        Hero = hero;
        Level = 1;
        Experience = 0;
        Gold = 0;
        WeaponTier = 0;
        ArmorTier = 0;
        Potions = 1;
        ArtifactClues = 0;
        MaxStamina = 100f;
        MaxHealth = HeroDefinition.MaxHealth(hero);
        Health = MaxHealth;
        Stamina = MaxStamina;
        IsDead = false;
        InputEnabled = true;
        attackCooldown = 0f;
        specialCooldown = 0f;
        dodgeCooldown = 0f;
        dodgeTimer = 0f;
        invulnerabilityTimer = 0f;
        staminaRegenDelay = 0f;
        isDodging = false;
        dodgeDirection = Vector3.forward;
        lastMovement = Vector3.forward;
    }

    private void Update()
    {
        if (IsDead || !InputEnabled)
        {
            return;
        }

        attackCooldown = Mathf.Max(0f, attackCooldown - Time.deltaTime);
        specialCooldown = Mathf.Max(0f, specialCooldown - Time.deltaTime);
        dodgeCooldown = Mathf.Max(0f, dodgeCooldown - Time.deltaTime);
        invulnerabilityTimer = Mathf.Max(0f, invulnerabilityTimer - Time.deltaTime);
        staminaRegenDelay = Mathf.Max(0f, staminaRegenDelay - Time.deltaTime);

        if (!isDodging && staminaRegenDelay <= 0f)
        {
            Stamina = Mathf.Min(MaxStamina, Stamina + 18f * Time.deltaTime);
        }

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

        if (movement.sqrMagnitude > 0.01f)
        {
            lastMovement = movement.normalized;
        }

        if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            TryDodge(movement);
        }

        if (isDodging)
        {
            dodgeTimer -= Time.deltaTime;
            Vector3 dodgePosition = transform.position + dodgeDirection * 12f * Time.deltaTime;
            ClampPosition(ref dodgePosition);
            transform.position = dodgePosition;

            if (dodgeTimer <= 0f)
            {
                isDodging = false;
            }
        }
        else
        {
            Vector3 nextPosition = transform.position + movement * HeroDefinition.MoveSpeed(Hero) * Time.deltaTime;
            ClampPosition(ref nextPosition);
            transform.position = nextPosition;
        }

        if (Input.GetKeyDown(KeyCode.Space) && attackCooldown <= 0f)
        {
            Attack();
        }

        if (Input.GetKeyDown(KeyCode.Q) && specialCooldown <= 0f)
        {
            SpecialAttack();
        }
    }

    private void TryDodge(Vector3 movement)
    {
        if (isDodging || dodgeCooldown > 0f || Stamina < 25f)
        {
            return;
        }

        dodgeDirection = movement.sqrMagnitude > 0.01f ? movement.normalized : lastMovement;
        isDodging = true;
        dodgeTimer = 0.25f;
        invulnerabilityTimer = 0.35f;
        dodgeCooldown = 0.6f;
        staminaRegenDelay = 0.8f;
        Stamina -= 25f;
    }

    private void Attack()
    {
        attackCooldown = HeroDefinition.AttackCooldown(Hero);
        float damage = HeroDefinition.AttackDamage(Hero) * (1f + 0.15f * (Level - 1) + 0.25f * WeaponTier);
        DamageEnemies(transform.position, HeroDefinition.AttackRange(Hero), damage);
        SoundManager.Play("attack");
    }

    private void SpecialAttack()
    {
        if (Stamina < 30f)
        {
            return;
        }

        Stamina -= 30f;
        staminaRegenDelay = 1f;
        specialCooldown = HeroDefinition.SpecialCooldown(Hero);
        float damage = HeroDefinition.SpecialDamage(Hero) * (1f + 0.15f * (Level - 1) + 0.25f * WeaponTier);
        SoundManager.Play("special");

        if (Hero == HeroType.Rogue)
        {
            Vector3 dashPosition = transform.position + lastMovement * 4f;
            ClampPosition(ref dashPosition);
            transform.position = dashPosition;
            DamageEnemies(transform.position, 3f, damage);
        }
        else if (Hero == HeroType.Warrior)
        {
            DamageEnemies(transform.position, 4f, damage);
        }
        else
        {
            DamageEnemies(transform.position, 6f, damage);
        }
    }

    private void DamageEnemies(Vector3 center, float radius, float damage)
    {
        Collider[] hits = Physics.OverlapSphere(center, radius);

        foreach (Collider hit in hits)
        {
            EnemyCharacter enemy = hit.GetComponentInParent<EnemyCharacter>();

            if (enemy != null && enemy.TakeDamage(damage))
            {
                GainExperience(enemy.ExperienceReward);
                Gold += enemy.GoldReward;
            }
        }
    }

    public void GainExperience(int amount)
    {
        Experience += amount;

        while (Experience >= ExperienceRequired)
        {
            Experience -= ExperienceRequired;
            Level++;
            MaxHealth += 15f;
            Health = MaxHealth;
            Stamina = MaxStamina;

            if (LeveledUp != null)
            {
                LeveledUp.Invoke(Level);
            }
        }
    }

    public void AddGold(int amount)
    {
        Gold += amount;
    }

    public void AddPotion(int amount)
    {
        Potions += amount;
    }

    public void AddArtifactClue()
    {
        ArtifactClues++;
    }

    public void EquipWeapon(int tier)
    {
        if (tier > WeaponTier)
        {
            WeaponTier = tier;
        }
    }

    public void EquipArmor(int tier)
    {
        if (tier > ArmorTier)
        {
            int difference = tier - ArmorTier;
            ArmorTier = tier;
            MaxHealth += 20f * difference;
            Health += 20f * difference;
        }
    }

    public bool UsePotion()
    {
        if (Potions <= 0 || (Health >= MaxHealth && Stamina >= MaxStamina))
        {
            return false;
        }

        Potions--;
        Health = MaxHealth;
        Stamina = MaxStamina;
        return true;
    }

    public void TakeDamage(float amount)
    {
        if (IsDead || invulnerabilityTimer > 0f)
        {
            return;
        }

        float reduction = Mathf.Max(0.2f, 1f - 0.1f * ArmorTier);
        Health = Mathf.Max(0f, Health - amount * reduction);
        SoundManager.Play("hit");

        if (Health <= 0f)
        {
            IsDead = true;
            isDodging = false;
        }
    }

    public void Restore(float health, float stamina, int level, int experience, int gold, int weaponTier, int armorTier, int potions, int artifactClues, Vector3 position)
    {
        Level = Mathf.Max(1, level);
        Experience = Mathf.Max(0, experience);
        Gold = Mathf.Max(0, gold);
        WeaponTier = Mathf.Max(0, weaponTier);
        ArmorTier = Mathf.Max(0, armorTier);
        Potions = Mathf.Max(0, potions);
        ArtifactClues = Mathf.Max(0, artifactClues);
        MaxHealth = HeroDefinition.MaxHealth(Hero) + 15f * (Level - 1) + 20f * ArmorTier;
        Health = Mathf.Clamp(health, 1f, MaxHealth);
        Stamina = Mathf.Clamp(stamina, 0f, MaxStamina);
        ClampPosition(ref position);
        transform.position = position;
        IsDead = false;
        isDodging = false;
        attackCooldown = 0f;
        specialCooldown = 0f;
        dodgeCooldown = 0f;
        dodgeTimer = 0f;
        invulnerabilityTimer = 0f;
        staminaRegenDelay = 0f;
        InputEnabled = true;
    }

    private void ClampPosition(ref Vector3 position)
    {
        position.x = Mathf.Clamp(position.x, -23f, 23f);
        position.y = 1f;
        position.z = Mathf.Clamp(position.z, -23f, 23f);
    }

    private void LateUpdate()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null)
        {
            return;
        }

        mainCamera.transform.position = transform.position + new Vector3(0f, 12f, -10f);
        mainCamera.transform.LookAt(transform.position);
    }
}
