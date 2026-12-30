using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CodeBase.Runtime.Meta.MainMenu.NewGame.UI
{
    public sealed class CharacterCreationView : MonoBehaviour
    {
        [SerializeField] private TMP_InputField _nameInputField;
        [SerializeField] private Transform _content;
        [SerializeField] private Button _cancelButton;
        [SerializeField] private Button _saveButton;
    }
}