using System;
using System.Security.Cryptography.X509Certificates;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;


namespace AICombatChanges.EntityClass
{

    internal class WolfAttack : AiTaskMeleeAttack
    {

        public WolfAttack(EntityAgent entity, JsonObject taskConfig, JsonObject aiConfig) : base(entity, taskConfig, aiConfig)
        {
            
        }
        
        private int ticksSinceAttack;
        private bool hasAttacked;
        float snareDuration = 45f;
        public override void StartExecute()
        {
            base.StartExecute();
            ticksSinceAttack = 0;
            hasAttacked = false;
        }

        public override bool ContinueExecute(float dt)
        {
            if (hasAttacked)
            {
                ticksSinceAttack++;
            }
            if (ticksSinceAttack >= snareDuration && this.targetEntity is EntityPlayer)
            {
                targetEntity.Stats.Remove("walkspeed", "mymod:speedbuff");
            }
            return base.ContinueExecute(dt);
        }

        protected override void attackTarget()
        {
            base.attackTarget();
            knockbackStrength = 0f;
            if (this.targetEntity is EntityPlayer)
            {
                if (entity.Code.Equals("wolfmeleesnare"))
                {
                    entity.Api.Logger.Event("get snared retard\n");
                }

                targetEntity.Stats.Set("walkspeed", "mymod:speedbuff", -0.8f, true);
                hasAttacked = true;
            }

        }

    }     
}


