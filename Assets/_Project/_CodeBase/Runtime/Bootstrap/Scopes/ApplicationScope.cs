using CodeBase.Runtime.Bootstrap.GameStates;
using CodeBase.Runtime.Common.PlayerProfile;
using CodeBase.Runtime.Common.UI.CursorControl;
using Modules.ApplicationSpecific;
using Modules.AssetManagement.Catalogs;
using Modules.AssetManagement.Configs;
using Modules.AssetManagement.Objects;
using Modules.Audio;
using Modules.CameraControl;
using Modules.EventBus;
using Modules.GameStateManagement;
using Modules.Input;
using Modules.SceneManagement;
using Modules.Scopes;
using Modules.UI.UIViewSystem.Management;
using Modules.Util.Timers;
using Modules.Util.UnityUtil;
using Modules.Vibrations;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Runtime.Bootstrap.Scopes
{
    public sealed class ApplicationScope : LifetimeScope
    {
        [SerializeField] private AssetReference _catalogsCollection;

        protected override void Configure(IContainerBuilder builder)
        {
            Application.backgroundLoadingPriority = ThreadPriority.High;
            DontDestroyOnLoad(this);

            builder.RegisterComponentOnNewGameObject<ApplicationActivity>(Lifetime.Singleton)
                .DontDestroyOnLoad()
                .AsImplementedInterfaces();

            builder.Register<UnityMainThreadDispatcher>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.UseEntryPoints(entryPoints =>
            {
                entryPoints.Add<GameActivity>();
                entryPoints.Add<GameStateMachine>();
                entryPoints.Add<AudioService>();
                entryPoints.Add<VibrationService>();
                entryPoints.Add<CursorController>();

                entryPoints.Add<InitializationState>();
                entryPoints.Add<UIService>();
            });

            builder.Register<EventBus>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<TimerProvider>(Lifetime.Singleton).AsImplementedInterfaces()
                .WithParameter(this);
            builder.Register<ScopeProvider>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<AssetCatalogProvider>(Lifetime.Singleton).AsImplementedInterfaces()
                .WithParameter(_catalogsCollection);
            builder.Register<ConfigProvider>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<ObjectProvider>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.Register<SceneLoader>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.Register<InputService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<CameraService>(Lifetime.Singleton).AsImplementedInterfaces();

            builder.Register<PlayerProfile>(Lifetime.Singleton).AsImplementedInterfaces();
        }
    }
}