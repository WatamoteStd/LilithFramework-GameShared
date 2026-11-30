
using System.Numerics;
using Shared.GameData.Entities.Interfaces;
using Shared.GameData.Entities.StatusEffects;
using Shared.GameData.Items;
using Shared.GameData.Units;
using Shared.GameData.Units.Property;

namespace Shared.GameData.Entities.Classes; 

public abstract class EntityBase : IDamagable
{
    public event Action<EntityBase>? OnDie;
    public event Action? OnRespawn;

    /// <summary>
    /// Fires after damage is applied: the victim, how much health it actually
    /// lost, and who caused it. Only used for the cosmetic damage number, so
    /// nothing listens to it on entities nobody watches.
    /// </summary>
    public event Action<EntityBase, float, DamageTypes, EntityBase>? OnDamagedTaked;

    public EntityStates CurrentState {get; protected set;} = EntityStates.Idle;


    public ushort EntityId {get; protected set;}
    public bool NeedtsBaseline {get; set;}
    public Vector3 Position {get; protected set;}
    protected Vector3 _spawnPosition;
    public byte Rotation {get; protected set;}
    public MatchTeam EntityTeam {get; protected set;}
    public float Radius {get; protected set;}
    protected UnitData _dllData {get; set;}
    public HeroId Hero {get; protected set;}
    public float Gold {get; protected set;} = 1500f;
    public int GoldReward {get; protected set;}

    protected float _health = 200;
    protected float _maxHealth = 200;
    protected float _mana = 0;
    protected float _maxMana = 0;
    public float Health
    {
        get => _health;
        set
        {
            _health = Math.Clamp(value, 0, _maxHealth);
        }
    }
    public float MaxHealth => _maxHealth;
    public float HealthRegen {get; protected set;}
    public float Mana
    {
        get => _mana;
        set
        {
            _mana = Math.Clamp(value, 0, _maxMana);
        }
    }
    public float MaxMana => _maxMana;
    public float ManaRegen {get; protected set;}
    public float Speed {get; protected set;} = 5.0f;
    public float Damage {get; protected set;} = 23f;
    public float Armor {get; protected set;} = 1f;
    public float BasicAttackTime {get; protected set;} = 1.75f;

    /// <summary>
    /// Delay between the start of a swing and the moment damage lands.
    /// Comes from unit data: it is a property of the character, not a constant.
    /// Buildings do not use it.
    /// </summary>
    public float WindUpTime {get; protected set;} = 0.25f;

    public List<ActiveStatusEffect> StatusEffects {get; protected set;} = new();
    protected List<ActiveStatusEffect> _deletableEffects {get;} = new();

    protected float _attackSpeed = 100f;

    /// <summary>
    /// Attack rate in percent of the base rate, 100 means unchanged.
    /// Items add to it; the whole swing is divided by (AttackSpeed / 100),
    /// so +20 attack speed always means +20 percent damage per second.
    /// </summary>
    public float AttackSpeed
    {
        get => _attackSpeed;
        set => _attackSpeed = Math.Clamp(value, GameRules.MIN_ATTACK_SPEED, GameRules.MAX_ATTACK_SPEED);
    }

    /// <summary>
    /// Seconds from one attack start to the next. BasicAttackTime stays the
    /// clean base value, so removing an item restores the original rate.
    /// </summary>
    public float AttackInterval => BasicAttackTime * (100f / AttackSpeed);

    /// <summary>
    /// Wind-up scaled by attack speed. Keeping it proportional to the interval
    /// means the hit always lands at the same point of the swing.
    /// </summary>
    public float EffectiveWindUpTime => WindUpTime * (100f / AttackSpeed);

    public float AttackRange {get; protected set;} = 2.0f;
    public AttackTypes AttackType {get; protected set;} = AttackTypes.Melee;
    public float FieldOfView {get; protected set;} = 50f;


    protected float _respawnTime = 5.0f;
    protected float _curRespawnTime;

    public EntityBase(ushort entityId, Vector3 spawnPos, MatchTeam team, HeroId hero, byte rotation = 0)
    {
        
        EntityId = entityId;
        Position = spawnPos;
        Rotation = rotation;
        _spawnPosition = spawnPos;
        EntityTeam = team;
        Hero = hero;

        if(hero != HeroId.None && UnitsLibrary.TryGetHero(hero, out UnitData data))
        {
            _dllData = data;

            _maxHealth = data.BaseHealth;
            _health = _maxHealth;
            _maxMana = data.BaseMana;
            Mana = _maxMana;
            ManaRegen = data.ManaRegen;
            Radius = data.Radius;
            Damage = data.Damage;
            AttackRange = data.AttackRange;
            BasicAttackTime = data.BasicAttackTime;
            WindUpTime = data.WindUpTime;
            AttackType = data.AttackType;
            Speed = data.MoveSpeed;
            HealthRegen = data.HealthRegen;
            GoldReward = data.GoldReward;
            Armor = data.Armor;
        }

    }

    public virtual void Update(float deltaTime)
    {
        
        Regenerate(deltaTime);

    }
    
    public virtual void Die(EntityBase killer)
    {
        if(CurrentState == EntityStates.Dead) return;
        CurrentState = EntityStates.Dead;
        _curRespawnTime = _respawnTime;

        foreach(var effect in StatusEffects)
        {
            if(effect.Data.IsPersistant) continue;
            _deletableEffects.Add(effect);
        }
        foreach(var effect in _deletableEffects)
        {
            StatusEffects.Remove(effect);
        }
        _deletableEffects.Clear();

        RecalculateAllStats();
        
        OnDie?.Invoke(killer);
    }

    public virtual void TakeDamage(float value, DamageTypes dmgType, EntityBase attacker)
    {

        if(CurrentState == EntityStates.Dead) return;

        float dmgMultiply = 1;
        float finalDmg = 0;

        switch(dmgType)
        {
            
            case DamageTypes.Physsical:
                {
                    

                    if(Armor > 0)
                    {
                        dmgMultiply = GameRules.ARMOR_CONST / (GameRules.ARMOR_CONST + Armor);
                    }
                    else if(Armor < 0)
                    {
                        dmgMultiply = 2f - (GameRules.ARMOR_CONST / (GameRules.ARMOR_CONST - Armor));
                    }

                    finalDmg = value * dmgMultiply;

                    Health -= finalDmg;

                }
            break;

            case DamageTypes.Magical:
                {
                    
                    finalDmg = value; 
                    Health -= finalDmg;

                }
            break;

            case DamageTypes.Pure:
                {
                    finalDmg = value;
                    Health -= finalDmg;
                }
            break;

        }

        if(Health <= 0) Die(attacker);

        if(finalDmg > 0.0f) OnDamagedTaked?.Invoke(this, finalDmg, dmgType, attacker);

    }

    public bool IsInAttackRange(EntityBase target)
    {
        
        float dx = target.Position.X - Position.X;
        float dz = target.Position.Z - Position.Z;

        float distSquared = (dx * dx) + (dz * dz);
        
        float effectiveRange = AttackRange + Radius + target.Radius;
        float rangeSqueared = effectiveRange * effectiveRange;

        return distSquared <= rangeSqueared;

    }

    protected void Regenerate(float deltaTime)
    {
        
        Health += HealthRegen * deltaTime;
        Mana += ManaRegen * deltaTime;

    }

    public virtual void Respawn()
    {
        
        CurrentState = EntityStates.Idle;
        Health = MaxHealth;
        Mana = MaxMana;
        Position = _spawnPosition; 

    }
    public virtual void ChangeGold(float value, ItemStatAction action)
    {
        switch(action)
        {
            case ItemStatAction.Increase:
                Gold += value;
            break;
            case ItemStatAction.Decrease:
                Gold -= value;
            break;  
        }

    }

    public virtual void RecalculateAllStats()
    {
        


    }


}