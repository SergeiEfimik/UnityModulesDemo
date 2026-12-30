using System;
using CodeBase.Runtime.Meta.MainMenu.NewGame.UI;
using CodeBase.Runtime.Meta.MainMenu.Settings.UI;
using Cysharp.Threading.Tasks;
using Modules.ApplicationSpecific;
using Modules.GameStateManagement;
using Modules.UI.UIViewSystem.Base;
using Modules.Util.UnityUtil.Extensions;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace CodeBase.Runtime.Meta.MainMenu.UI
{
    public sealed class MainMenuPopup : BaseUIView
    {
        [SerializeField] private MainMenuView _mainMenuView;
        [SerializeField] private SettingsView _settingsView;
        [SerializeField] private CharacterCreationView _characterCreationView;

        private MainMenuViewModel _mainMenuViewModel;
        private SettingsViewModel _settingsViewModel;

        [Inject]
        public override void Construct(LifetimeScope scope)
        {
            base.Construct(scope);

            _mainMenuViewModel = new MainMenuViewModel(
                Resolve<IApplicationActivity>(),
                Resolve<IGameStateMachine>());
            _mainMenuView.Initialize(_mainMenuViewModel);

            _settingsViewModel = new SettingsViewModel();
            _settingsView.Initialize(_settingsViewModel);
        }

        public override async UniTask ShowSelf(Action afterShowCallback = null)
        {
            await base.ShowSelf(afterShowCallback);

            switch ((Context as MainMenuPopupContext)!.OpenView)
            {
                case MainMenuPopupOpenView.GameSettings:
                    _settingsView.gameObject.SetActive(true);
                    break;
                case MainMenuPopupOpenView.CharacterCreation:
                    _characterCreationView.gameObject.SetActive(true);
                    break;
                case MainMenuPopupOpenView.MainMenu:
                default:
                    _mainMenuView.Show();
                    break;
            }
        }

        protected override async UniTask BeforeShow()
        {
            await base.BeforeShow();

            switch ((Context as MainMenuPopupContext)!.OpenView)
            {
                case MainMenuPopupOpenView.GameSettings:
                    PrepareGameSettings();
                    break;
                case MainMenuPopupOpenView.CharacterCreation:
                    PrepareCharacterCreation();
                    break;
                case MainMenuPopupOpenView.MainMenu:
                default:
                    PrepareMainMenu();
                    break;
            }
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            _mainMenuViewModel.Dispose();
        }

        private void PrepareMainMenu()
        {
            _settingsView.SetActive(false);
            _characterCreationView.SetActive(false);
        }

        private void PrepareGameSettings()
        {
            _mainMenuView.SetActive(false);
            _characterCreationView.SetActive(false);
        }

        private void PrepareCharacterCreation()
        {
            _mainMenuView.SetActive(false);
            _settingsView.SetActive(false);
        }
    }
}