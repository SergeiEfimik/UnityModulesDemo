namespace CodeBase.Runtime.Common.UI.CursorControl
{
    public interface ICursorController
    {
        void Enable();
        void Disable();
        void SetState(CursorState state);
        void ResetToDefault();
    }
}