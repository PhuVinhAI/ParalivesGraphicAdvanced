using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using ParalivesGraphicAdvanced.Configuration;
using ParalivesGraphicAdvanced.Graphics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ParalivesGraphicAdvanced.Core
{
    public sealed class ModRuntime : IDisposable
    {
        private readonly Plugin _plugin;
        private Harmony _harmony;
        private GraphicsController _controller;
        private bool _disposed;

        public ModRuntime(Plugin plugin)
        {
            _plugin = plugin;
        }

        public void Initialize()
        {
            AdvancedGraphicsSettings settings = AdvancedGraphicsSettings.CreateDefaults();
            ConfigStore config = new ConfigStore(_plugin.Config, settings, _plugin.Log);
            config.BindAndLoad();

            _controller = new GraphicsController(settings, config, _plugin.Log);
            settings.InitializeActions(_controller.ApplyNow, _controller.ResetToBalancedDefaults);

            PgaServices.Settings = settings;
            PgaServices.Config = config;
            PgaServices.Controller = _controller;
            PgaServices.Logger = _plugin.Log;

            _harmony = new Harmony(Plugin.Guid);
            _harmony.PatchAll(Assembly.GetExecutingAssembly());

            SceneManager.sceneLoaded += OnSceneLoaded;
            _plugin.StartCoroutine(InitializeWhenGameIsReady());
            _plugin.Log.LogInfo(Plugin.Name + " " + Plugin.Version + " initialized. Waiting for Paralives settings...");
        }

        private IEnumerator InitializeWhenGameIsReady()
        {
            while (Settings.Instance == null)
            {
                yield return null;
            }

            Setting.Video video = null;
            while (video == null)
            {
                try
                {
                    video = Settings.Get<Setting.Video>();
                }
                catch
                {
                    video = null;
                }

                if (video == null)
                {
                    yield return null;
                }
            }

            // Allow managers that consume compiled settings to finish their first Start/Update pass.
            yield return null;
            yield return null;

            _controller.CaptureOriginalState();
            _controller.ApplyNow();
            PgaServices.IsReady = true;
            _plugin.Log.LogInfo("Advanced graphics runtime is ready. Open Settings > Video to edit the injected options.");
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (_disposed || _controller == null || !PgaServices.IsReady || !PgaServices.Settings.ApplyAfterSceneLoad)
            {
                return;
            }

            _plugin.StartCoroutine(ApplyAfterSceneInitialization());
        }

        private IEnumerator ApplyAfterSceneInitialization()
        {
            yield return null;
            yield return null;
            _controller.ApplyNow();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            SceneManager.sceneLoaded -= OnSceneLoaded;

            if (_controller != null)
            {
                if (PgaServices.Settings != null && PgaServices.Settings.RestoreOnUnload)
                {
                    _controller.RestoreOriginalState();
                }

                _controller.Dispose();
            }

            if (PgaServices.Config != null)
            {
                PgaServices.Config.SaveAll();
            }

            if (_harmony != null)
            {
                _harmony.UnpatchSelf();
                _harmony = null;
            }

            PgaServices.Clear();
        }
    }
}
