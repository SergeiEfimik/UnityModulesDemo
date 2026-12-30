using UnityEngine;

namespace Modules.UI.ScreenManagement
{
    public interface ISafeAreaRect
    {
        void UpdateRect(Vector4 screenData, float bannerHeight = 0f);
    }
}