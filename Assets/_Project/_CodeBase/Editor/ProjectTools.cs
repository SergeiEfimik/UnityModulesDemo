using Modules.Tools.Editor;

namespace CodeBase.Editor
{
    public static partial class ProjectTools
    {
        private const string MenuBarName = CommonProjectTools.MenuBarName;
        private const int StartPriority = CommonProjectTools.NextFreePriority;
        private const int PriorityOffset = CommonProjectTools.PriorityOffset;

        private const int AlignSceneCameraPriority = StartPriority + PriorityOffset * 0;
        private const int ReplacePrefabInSpawnersPriority = AlignSceneCameraPriority + 1;
        private const int DetectSpriteOverlapPriority = AlignSceneCameraPriority + 2;
        private const int CheckYPositionPriority = AlignSceneCameraPriority + 3;
        private const int ChangePngCanvasPriority = AlignSceneCameraPriority + 4;
    }
}