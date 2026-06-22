//using Colossal.Serialization.Entities;
//using Game;
//using Game.Common;
//using Game.Objects;
//using Game.Tools;
//using StarQ.Shared.Extensions;
//using Unity.Burst;
//using Unity.Collections;
//using Unity.Entities;
//using Unity.Jobs;

//namespace CustomizeEditorComponent.System
//{
//    public partial class TreeEffectDisabler : GameSystemBase
//    {
//        private EntityQuery plantQuery;
//        private ModificationBarrier1 m_ModificationBarrier1;
//        private float NextUpdateTime;

//        protected override void OnCreate()
//        {
//            base.OnCreate();
//            m_ModificationBarrier1 = WorldHelper.GetSystem<ModificationBarrier1>();
//            Mod.m_Setting.onSettingsApplied += OnSettingsChanged;
//            plantQuery = SystemAPI
//                .QueryBuilder()
//                .WithAll<Plant, SubObject>()
//                .WithNone<Temp, Deleted, Owner>()
//                .Build();
//            RequireForUpdate(plantQuery);
//        }

//        private void OnSettingsChanged(Game.Settings.Setting setting)
//        {
//            RefreshOrDisable();
//        }

//        private void RefreshOrDisable()
//        {
//            if (!WorldHelper.IsGameOrEditor)
//                return;
//            if (WorldHelper.IsEditor && Mod.m_Setting.DisableEffectSource)
//            {
//                Enabled = true;
//            }
//            else
//                Enabled = false;
//        }

//        protected override void OnGameLoadingComplete(Purpose purpose, GameMode mode)
//        {
//            base.OnGameLoadingComplete(purpose, mode);
//            RefreshOrDisable();
//        }

//        protected override void OnUpdate()
//        {
//            if (SystemAPI.Time.ElapsedTime < NextUpdateTime)
//                return;

//            NextUpdateTime = (float)SystemAPI.Time.ElapsedTime + 1f;

//            if (!plantQuery.IsEmptyIgnoreFilter)
//            {
//                RemoveGizmosJob job = new()
//                {
//                    EditorContainerLookup = SystemAPI.GetComponentLookup<EditorContainer>(true),
//                    DeletedLookup = SystemAPI.GetComponentLookup<Deleted>(true),
//                    ECB = m_ModificationBarrier1.CreateCommandBuffer().AsParallelWriter(),
//                };

//                JobHandle jobHandle1 = job.ScheduleParallel(plantQuery, Dependency);
//                m_ModificationBarrier1.AddJobHandleForProducer(jobHandle1);
//            }
//        }

//        [BurstCompile]
//        public partial struct RemoveGizmosJob : IJobEntity
//        {
//            [ReadOnly]
//            public ComponentLookup<EditorContainer> EditorContainerLookup;

//            [ReadOnly]
//            public ComponentLookup<Deleted> DeletedLookup;

//            public EntityCommandBuffer.ParallelWriter ECB;

//            public void Execute([ChunkIndexInQuery] int chunkIndex, DynamicBuffer<SubObject> buffer)
//            {
//                for (int i = buffer.Length - 1; i >= 0; i--)
//                {
//                    Entity obj = buffer[i].m_SubObject;

//                    if (obj == Entity.Null)
//                        continue;

//                    if (!EditorContainerLookup.HasComponent(obj))
//                        continue;

//                    buffer.RemoveAt(i);
//                    if (!DeletedLookup.HasComponent(obj))
//                        ECB.AddComponent<Deleted>(chunkIndex, obj);
//                }
//            }
//        }
//    }
//}
