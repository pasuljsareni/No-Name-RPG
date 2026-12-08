using System;
using System.Collections.Generic;
using System.Text;

public interface IDamageable
{
    public int CurrentHP { get; }
    public int MaxHP { get; }
    public bool IsAlive { get; }

    public void TakeDamage(int amount, DamageTypes damageType);
}

public interface IUsable
{
    public void Use(Entity user, Entity meta);
}