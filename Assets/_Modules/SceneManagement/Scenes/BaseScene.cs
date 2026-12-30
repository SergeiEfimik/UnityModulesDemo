namespace Modules.SceneManagement.Scenes
{
    /// <summary>
    /// To load scene via SceneLoader you need to create BaseScene inheritor.<br/>
    /// The name of the inheritor must follow the rule: 'NameOfScene' + 'Scene'.<br/>
    /// So you don't have to use ends 'Scene' in the scene name.
    /// </summary>
    public abstract class BaseScene : ISceneAsset { }
}