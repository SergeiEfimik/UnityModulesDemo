using UnityEngine;

namespace Modules.Util.Configs.Data
{
    public enum ConditionOperand
    {
        [InspectorName("-")] None = 0,
        [InspectorName("Any")] Any = 1,
        [InspectorName("=")] Equal = 2,
        [InspectorName(">")] Greater = 3,
        [InspectorName(">=")] GreaterEqual = 4,
        [InspectorName("<")] Less = 5,
        [InspectorName("<=")] LessEqual = 6,
        [InspectorName("!=")] NotEqual = 7,
    }
}