public enum HeroType
{
    Warrior,
    Mage,
    Rogue
}

public static class HeroDefinition
{
    public static string DisplayName(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return "Warrior";
            case HeroType.Mage:
                return "Mage";
            case HeroType.Rogue:
                return "Rogue";
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static string Description(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return "High strength and defense";
            case HeroType.Mage:
                return "Spells and ranged attacks";
            case HeroType.Rogue:
                return "Stealth and agility";
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static string SpecialName(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return "Shockwave";
            case HeroType.Mage:
                return "Arcane Nova";
            case HeroType.Rogue:
                return "Shadow Dash";
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float MaxHealth(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 140f;
            case HeroType.Mage:
                return 90f;
            case HeroType.Rogue:
                return 100f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float MoveSpeed(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 4.2f;
            case HeroType.Mage:
                return 4.5f;
            case HeroType.Rogue:
                return 5.5f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float AttackDamage(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 26f;
            case HeroType.Mage:
                return 20f;
            case HeroType.Rogue:
                return 14f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float AttackRange(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 2.2f;
            case HeroType.Mage:
                return 5.5f;
            case HeroType.Rogue:
                return 2.2f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float AttackCooldown(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 0.65f;
            case HeroType.Mage:
                return 0.8f;
            case HeroType.Rogue:
                return 0.35f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float SpecialDamage(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 45f;
            case HeroType.Mage:
                return 40f;
            case HeroType.Rogue:
                return 35f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }

    public static float SpecialCooldown(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 4f;
            case HeroType.Mage:
                return 3.5f;
            case HeroType.Rogue:
                return 2.5f;
            default:
                throw new System.ArgumentOutOfRangeException(nameof(hero));
        }
    }
}
