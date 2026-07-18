using BepInEx.Logging;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Utilities;

namespace ParalivesGraphicAdvanced.Integration
{
    public sealed class GameSettingsAdapter
    {
        private readonly ManualLogSource _logger;
        private readonly ReflectionSnapshot _snapshot = new ReflectionSnapshot();
        private bool _captured;

        public GameSettingsAdapter(ManualLogSource logger)
        {
            _logger = logger;
        }

        public void Capture()
        {
            if (_captured || Settings.Instance == null)
            {
                return;
            }

            CapturePerformance();
            CaptureTerrain();
            CaptureGameplay();
            CaptureFreeCamera();
            _captured = true;
        }

        public void Apply(AdvancedGraphicsSettings settings)
        {
            if (Settings.Instance == null)
            {
                return;
            }

            object performance = Settings.GetByClassName("Setting.Performance");
            if (performance != null)
            {
                Set(performance, settings.MaximumCharacterRenderDistance, "MaximumDistanceToRenderCharacter");
                Set(performance, settings.AlwaysKeepNpcVisualsLoaded, "AlwaysKeepNPCVisualsLoaded");
                Set(performance, settings.NeverLoadNpcVisuals, "NeverLoadNPCVisuals");
                Set(performance, settings.MaximumNpcUnloadDistance, "MaximumDistanceToUnloadNPC");
                Set(performance, settings.NpcLoadDelaySeconds, "NPCLoadTimer");
                Set(performance, settings.NpcUnloadDelaySeconds, "NPCUnloadTimer");
                ReflectionUtil.Invoke(performance, "UpdateWhenDirty");
            }

            object terrain = Settings.GetByClassName("Setting.Terrain");
            if (terrain != null)
            {
                Set(terrain, settings.Terrain3DMeshesCastShadows, "CastShadows");
                ApplySelectedGrassProfile(settings, terrain);
                ReflectionUtil.Invoke(terrain, "UpdateWhenDirty");
                MarkTerrainMeshesDirty();
            }

            object gameplay = Settings.GetByClassName("Setting.Gameplay");
            if (gameplay != null)
            {
                Set(gameplay, settings.CeilingsCastShadows, "CeilingsCastShadows");
                ReflectionUtil.Invoke(gameplay, "UpdateWhenDirty");
            }

            object freeCamera = Settings.GetByClassName("Setting.FreeCamera");
            if (freeCamera != null)
            {
                Set(freeCamera, settings.CameraFieldOfView, "FieldOfView");
                ReflectionUtil.Invoke(freeCamera, "UpdateWhenDirty");
            }
        }

        public void Restore()
        {
            _snapshot.Restore();

            object terrain = Settings.Instance != null ? Settings.GetByClassName("Setting.Terrain") : null;
            object gameplay = Settings.Instance != null ? Settings.GetByClassName("Setting.Gameplay") : null;
            object performance = Settings.Instance != null ? Settings.GetByClassName("Setting.Performance") : null;
            object freeCamera = Settings.Instance != null ? Settings.GetByClassName("Setting.FreeCamera") : null;
            ReflectionUtil.Invoke(terrain, "UpdateWhenDirty");
            ReflectionUtil.Invoke(gameplay, "UpdateWhenDirty");
            ReflectionUtil.Invoke(performance, "UpdateWhenDirty");
            ReflectionUtil.Invoke(freeCamera, "UpdateWhenDirty");
            MarkTerrainMeshesDirty();
        }

        private void CapturePerformance()
        {
            object target = Settings.GetByClassName("Setting.Performance");
            Capture(target, "MaximumDistanceToRenderCharacter");
            Capture(target, "AlwaysKeepNPCVisualsLoaded");
            Capture(target, "NeverLoadNPCVisuals");
            Capture(target, "MaximumDistanceToUnloadNPC");
            Capture(target, "NPCLoadTimer");
            Capture(target, "NPCUnloadTimer");
        }

        private void CaptureTerrain()
        {
            Capture(Settings.GetByClassName("Setting.Terrain"), "CastShadows");
        }

        private void CaptureGameplay()
        {
            Capture(Settings.GetByClassName("Setting.Gameplay"), "CeilingsCastShadows");
        }

        private void CaptureFreeCamera()
        {
            Capture(Settings.GetByClassName("Setting.FreeCamera"), "FieldOfView");
        }

        private void Capture(object target, string member)
        {
            if (target != null)
            {
                _snapshot.Capture(target, member);
            }
        }

        private void Set(object target, object value, string member)
        {
            if (!ReflectionUtil.SetMemberValue(target, value, member) && Core.PgaServices.Settings.VerboseLogging)
            {
                _logger.LogWarning("Game setting member not available: " + target.GetType().FullName + "." + member);
            }
        }


        private void ApplySelectedGrassProfile(AdvancedGraphicsSettings settings, object terrain)
        {
            if (!settings.OverrideSelectedGrassProfile)
            {
                return;
            }

            object video = Settings.GetByClassName("Setting.Video");
            object guid = ReflectionUtil.GetMemberValue(video, "GrassAndTerrain3DMeshRenderingDistance");
            if (guid == null)
            {
                return;
            }

            object quality = ReflectionUtil.Invoke(terrain, "GetTerrain3DMeshRenderingQualityByGUID", System.Convert.ToUInt64(guid));
            if (quality == null)
            {
                return;
            }

            _snapshot.Capture(quality, "MaxiumumRenderingDistanceForLow");
            _snapshot.Capture(quality, "MaxiumumRenderingDistanceForMedium");
            _snapshot.Capture(quality, "MaxiumumRenderingDistanceForFar");
            _snapshot.Capture(quality, "GroupingSize");
            Set(quality, settings.GrassLowDetailDistance, "MaxiumumRenderingDistanceForLow");
            Set(quality, settings.GrassMediumDetailDistance, "MaxiumumRenderingDistanceForMedium");
            Set(quality, settings.GrassFarDetailDistance, "MaxiumumRenderingDistanceForFar");
            Set(quality, settings.GrassCullingGroupingSize, "GroupingSize");
        }
        private static void MarkTerrainMeshesDirty()
        {
            try
            {
                System.Type managerType = ReflectionUtil.FindType("TerrainManager");
                object manager = managerType != null ? ReflectionUtil.GetMemberValue(managerType, "Instance") : null;
                object chunks = ReflectionUtil.GetMemberValue(manager, "Chunks");
                System.Collections.IEnumerable enumerable = ReflectionUtil.Enumerate(chunks);
                if (enumerable == null)
                {
                    return;
                }

                foreach (object chunk in enumerable)
                {
                    ReflectionUtil.SetMemberValue(chunk, true, "IsTerrain3dMeshesDirty");
                }
            }
            catch
            {
                // Terrain is not initialized in every scene.
            }
        }
    }
}
