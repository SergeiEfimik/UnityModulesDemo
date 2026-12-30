using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Meta.MainMenu.Settings.UI
{
    public sealed class SettingsView : MonoBehaviour
    {
        [SerializeField] private Slider _volumeSlider;
        [SerializeField] private Slider _musicSlider;

        [SerializeField] private Button _languageUILeftButton;
        [SerializeField] private Button _languageUIRightButton;
        [SerializeField] private TMP_Text _languageUIText;

        [SerializeField] private Toggle _voiceoverToggle;
        [SerializeField] private Slider _voiceSlider;
        [SerializeField] private Button _languageVoiceLeftButton;
        [SerializeField] private Button _languageVoiceRightButton;
        [SerializeField] private TMP_Text _languageVoiceText;

        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _saveButton;

        private SettingsViewModel _viewModel;

        public void Initialize(SettingsViewModel viewModel)
        {
            _viewModel = viewModel;
        }
    }
}