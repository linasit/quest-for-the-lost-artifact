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

    public static float MaxHealth(HeroType hero)
    {
        switch (hero)
        {
            case HeroType.Warrior:
                return 120f;
            case HeroType.Mage:
                return 80f;
            case HeroType.Rogue:
                return 90f;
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
                return 24f;
            case HeroType.Mage:
                return 18f;
            case HeroType.Rogue:
                return 12f;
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
                return 5f;
            case HeroType.Rogue:
                return 2f;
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
}
