using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour, IEntity
{
    public List<AbilityData> abilities;
    private IAbilitySystem abilitySystem;

    private void Start()
    {
        // abilitySystem = new AbilitySystem();
    }
}
