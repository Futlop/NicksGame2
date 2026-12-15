using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Create new ball")]
public class BallItem : ItemBase
{
    [SerializeField] float catchRateModifier = 1;

    public float CatchRateModifier => catchRateModifier;

    public override bool Use(Creature creature)
    {
        if(GameController.Instance.State == GameState.Battle)
            return true;

        return false;
    }
}
