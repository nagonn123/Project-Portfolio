using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Vintagestory.API.Common;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace AICombatChanges.EntityClass
{
    internal class WolfLogic : EntityAgent
    {

        public override void OnGameTick(float dt)
        {
            Entity[] nearbyEnt = this.World.GetEntitiesAround(this.Pos.XYZ, 10, 10, (ent) => ent.Code.Path.Contains("wolf") && ent.EntityId != this.EntityId);
            var entityTaskAi = this.GetBehavior<EntityBehaviorTaskAI>();
            if (entityTaskAi == null) return;

            IAiTask snareAttack = entityTaskAi.TaskManager.AllTasks.FirstOrDefault(t => t is WolfAttack);
            if (snareAttack == null) return;

            foreach (Entity entity in nearbyEnt)
            {
                if(!GetCurrentTask(entity))
                {
                    
                    if (!entityTaskAi.TaskManager.AllTasks.Contains(snareAttack))
                    {
                        
                        entityTaskAi.TaskManager.AddTask(snareAttack);
                        
                    }
                }
                else
                {
                    
                    if (!entityTaskAi.TaskManager.IsTaskActive("WolfAttack"))
                    {
                        snareAttack.FinishExecute(true);
                    }
                    
                    entityTaskAi.TaskManager.RemoveTask(snareAttack);
                }
                GetCurrentTask(entity);
            }
            base.OnGameTick(dt);
        }
        


        public bool GetCurrentTask(Entity entity)
        {
            EntityBehaviorTaskAI taskAi = entity.GetBehavior<EntityBehaviorTaskAI>();
            if (taskAi?.TaskManager?.ActiveTasksBySlot == null) return false;
            foreach (IAiTask activeTask in taskAi.TaskManager.ActiveTasksBySlot)
            {
                if (activeTask != null)
                {
                    string taskType = activeTask.GetType().Name;
                    if(taskType == "WolfAttack")
                    {
                        return true;
                        Api.Logger.Event("snare?");
                    }
                   
                }
            }

            return false;
        }
    }
}
