using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Items/Create new item")]
public class RecoveryItem : ItemBase
{
    [Header("HP")]
    [SerializeField] int hpAmount;
    [SerializeField] bool restoreMaxHP;

    [Header("PP")]
    [SerializeField] int ppAmount;
    [SerializeField] bool restoreMaxPP;

    [Header("Status")]
    [SerializeField] ConditionID status;
    [SerializeField] bool recoverAllStatus;

    [SerializeField] bool revive;
    [SerializeField] bool maxRevive;

    public override bool Use(Creature creature)
    {
        // Revives
        if(revive || maxRevive)
        {
            if(creature.HP > 0)
                return false;

            if(revive)
                creature.IncreaseHP(creature.MaxHP/2);
            else if(maxRevive)
                creature.IncreaseHP(creature.MaxHP);

            creature.CureStatus();

            return true;
        }

        // Other items can't be used on fainted creatures
        if(creature.HP == 0)
            return false;

        // HP restoration
        if(restoreMaxHP || hpAmount > 0)
        {
            if(creature.HP == creature.MaxHP)
                return false;

            if(restoreMaxHP)
                creature.IncreaseHP(creature.MaxHP);
            else
                creature.IncreaseHP(hpAmount);

            creature.IncreaseHP(hpAmount);
            return true;
        }

        // PP restoration
        if (restoreMaxPP)
        {
            creature.Moves.ForEach(m => m.IncreasePP(m.Base.PP));
            return true;
        }
        else if(ppAmount > 0)
        {
            creature.Moves.ForEach(m => m.IncreasePP(ppAmount));
            return true;
        }

        // Status restoration
        if(recoverAllStatus || status != ConditionID.none)
        {
            if(creature.Status == null && creature.VolatileStatus != null)
                return false;

            if (recoverAllStatus)
            {
                creature.CureStatus();
                creature.CureVolatileStatus();
            }
            else
            {
                if(creature.Status.ID == status)
                    creature.CureStatus();
                else if(creature.VolatileStatus.ID == status)
                    creature.CureVolatileStatus();
                else
                    return false;
            }

            return true;
        }

        return false;
    }
}
