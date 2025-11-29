using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BabySlime : Enemy
{
    private const int BabyHp = 5;

    protected override void Start()
    {
        _maxHealth = BabyHp;

        base.Start();

        gameObject.name = "Baby Slime";
    }
}
