using AICombatChanges.EntityClass;
using Vintagestory.API.Common.Entities;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using HarmonyLib;
using Vintagestory.GameContent;

namespace AICombatChanges
{
    public class AICombatChangesModSystem : ModSystem
    {

        
        public override void Start(ICoreAPI api)
        {
            base.Start(api);
            AiTaskRegistry.Register<WolfAttack>("wolfmeleesnare");
            api.RegisterEntity("wolflogic", typeof(WolfLogic));

            Mod.Logger.Notification("\n\n\n\nloading mod: " + Mod.Info.ModID + "\n\n\n\n");
            
        }

        public override void StartServerSide(ICoreServerAPI api)
        {
            base.StartServerSide(api);
            api.Event.OnEntitySpawn += CheckCurrentAiTasks;
        }

        public override void StartClientSide(ICoreClientAPI api)
        {
            base.StartClientSide(api);
        }
        public override bool ShouldLoad(EnumAppSide forSide)
        {
            return true;
        }
        public void CheckCurrentAiTasks(Entity entity)
        {
            if (entity.Api.Side != EnumAppSide.Server) return;

            var taskAi = entity.GetBehavior<EntityBehaviorTaskAI>();
            if (taskAi == null) return;

            // Now safe to inspect taskAi.TaskManager.ActiveTasksBySlot
        }

    }

}
