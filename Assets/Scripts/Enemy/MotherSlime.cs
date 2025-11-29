using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MotherSlime : Enemy
{
    private const int MotherHP = 20;
    [SerializeField] private GameObject _babySlime;

    protected override void Start()
    {
        _maxHealth = MotherHP;

        base.Start();

        gameObject.name = "Mother Slime";
    }

    protected override void Die()
    {
        Vector3 spawnOffset = new Vector3(0.5f, 0f, 0f);
        GameObject babySlime1 = Instantiate(_babySlime, this.gameObject.transform.position - spawnOffset, Quaternion.identity);
        GameObject babySlime2 = Instantiate(_babySlime, this.gameObject.transform.position + spawnOffset, Quaternion.identity);
        base.Die();
    }
}
