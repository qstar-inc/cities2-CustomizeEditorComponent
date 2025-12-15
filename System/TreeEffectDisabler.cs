using System.Diagnostics;
using Colossal.Serialization.Entities;
using Game;
using Game.Prefabs;
using Game.SceneFlow;
using StarQ.Shared.Extensions;
using Unity.Collections;
using Unity.Entities;

namespace CustomizeEditorComponent.System
{
    public partial class TreeEffectDisabler : GameSystemBase
    {
        private PrefabSystem prefabSystem;

        protected override void OnCreate()
        {
            base.OnCreate();
            prefabSystem =
                World.DefaultGameObjectInjectionWorld.GetOrCreateSystemManaged<PrefabSystem>();
            Mod.m_Setting.onSettingsApplied += OnSettingsChanged;
        }

        protected override void OnUpdate() { }

        private void OnSettingsChanged(Game.Settings.Setting setting)
        {
            RefreshOrDisable();
        }

        private void RefreshOrDisable()
        {
            if (!WorldHelper.IsGameOrEditor)
                return;
            if (WorldHelper.IsEditor && Mod.m_Setting.DisableEffectSource)
                ChangeEffectSource(false);
            else
                ChangeEffectSource(true);
        }

        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
        {
            base.OnGameLoadingComplete(purpose, mode);
            RefreshOrDisable();
        }

        public void ChangeEffectSource(bool change)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();
            EntityQuery eq = SystemAPI.QueryBuilder().WithAll<PlantData>().Build();

            var eqs = eq.ToEntityArray(Allocator.Temp);
            LogHelper.SendLog($"Looping through {eqs.Length} entities for ChangeEffectSource");
            foreach (var item in eqs)
            {
                if (
                    prefabSystem.TryGetPrefab(item, out PrefabBase prefab)
                    && prefab.TryGet(out EffectSource efs)
                )
                {
                    efs.active = change;
                    prefabSystem.UpdatePrefab(prefab);
                }
            }
            stopwatch.Stop();

            LogHelper.SendLog(
                $"Updated EffectSource for trees ({GameManager.instance.gameMode} mode) in {stopwatch.Elapsed.Duration()}"
            );
        }
    }
}
