using System;
using System.Collections.Generic;
using Modules.AssetManagement.Configs;
using Sirenix.OdinInspector;
using UnityEngine;
#if UNITY_EDITOR
using Modules.Util.Serialization;
using Modules.Util.UnityUtil.Extensions;
#endif

namespace Modules.UI.UIViewSystem.Configs
{
    [CreateAssetMenu(menuName = MenuCategory + nameof(UIViewSystem) + "/" + nameof(UIViewsConfig),
        fileName = nameof(UIViewsConfig))]
    public sealed class UIViewsConfig : ConfigAsset
    {
        [SerializeField] private int _startOrderValue;

        [ValidateInput("ValidateViews", "All views must be unique and have their own type")]
        [InfoBox("You can drag and change position of an each view to make it more/less prioritized")]
        [ListDrawerSettings(ShowFoldout = false, ShowPaging = false, OnBeginListElementGUI = "OnBeginListElementGUI")]
        [SerializeField] private List<UIViewConfig> _views;

        private Dictionary<Type, UIViewConfig> _configs;

        public int StartOrderValue => _startOrderValue;

        public Dictionary<Type, UIViewConfig> Configs
        {
            get
            {
                if (_configs == null)
                {
                    _configs = new Dictionary<Type, UIViewConfig>(_views.Count);

                    for (int i = 0; i < _views.Count; i++)
                    {
                        _views[i].Index = i;
                        var config = _views[i];
                        _configs[config.Type] = config;
                    }
                }

                return _configs;
            }
        }

#if UNITY_EDITOR
        private bool ValidateViews()
        {
            if (_views == null || _views.Count == 0)
                return false;

            var types = new HashSet<SerializedType>();
            bool result = true;

            for (int i = 0; i < _views.Count; i++)
            {
                var config = _views[i];

                if (config == null)
                    continue;

                config.Index = i;

                var type = config.Type;

                if (type == null)
                {
                    result = false;
                    continue;
                }

                types.Add(type);
            }

            return result && _views.Count == types.Count;
        }

        private void OnBeginListElementGUI(int index)
        {
            _views ??= new List<UIViewConfig>();

            if (index < 0 || index >= _views.Count)
                return;

            _views[index] ??= new UIViewConfig();

            if (_views[index].TryUpdateType())
                this.UpdateAsset();
        }
#endif
    }
}