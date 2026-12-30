namespace Modules.Tools.Editor
{
    public static partial class CommonProjectTools
    {
        public const string MenuBarName = "Project Tools/";
        public const int PriorityOffset = 20;
        public const int NextFreePriority = LastPriority;

        private const int StartPriority = 0;

        private const int DisableStartFromBootstrapScenePriority = StartPriority + PriorityOffset * 0;
        private const int ForceReserializeAllAssetsPriority = StartPriority + PriorityOffset * 1;
        private const int RenameAndSortAddressablesPriority = StartPriority + PriorityOffset * 2;
        private const int RevertTransformOverridesPriority = StartPriority + PriorityOffset * 3;
        private const int SetNameAsPrefabPriority = RevertTransformOverridesPriority + 1;
        private const int SortChildrenAlphabeticallyPriority = RevertTransformOverridesPriority + 2;
        private const int LastPriority = StartPriority + PriorityOffset * 4;
    }
}