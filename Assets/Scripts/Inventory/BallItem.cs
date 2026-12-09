using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Create new ball")]
public class BallItem : ItemBase
{
    public override bool Use(Creature creature)
    {
        return true;
    }
}
