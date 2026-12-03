using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;

public class ProjectConfigurationTests
{
    private PlayerInputActions actions;

    [SetUp]
    public void SetUp()
    {
        actions = new PlayerInputActions();
    }

    [TearDown]
    public void TearDown()
    {
        // Dispose() uses Destroy, which is not allowed in Edit Mode
        Object.DestroyImmediate(actions.asset);
    }

    // Game scripts call CompareTag with these names; an undefined tag throws at runtime
    [TestCase("Player")]
    [TestCase("Enemy")]
    [TestCase("PlayerAttack")]
    [TestCase("BossAttack")]
    [TestCase("Spikes")]
    [TestCase("Win")]
    public void RequiredTag_ExistsInProject(string tag)
    {
        Assert.Contains(tag, InternalEditorUtility.tags,
            "Tag '" + tag + "' is used by game scripts but missing from the Tag Manager");
    }

    [Test]
    public void BuildSettings_EnabledScenes_ExistOnDisk()
    {
        var enabledScenes = EditorBuildSettings.scenes.Where(s => s.enabled).ToArray();
        Assert.IsNotEmpty(enabledScenes, "No scenes are enabled in Build Settings");

        foreach (var scene in enabledScenes)
        {
            Assert.IsTrue(System.IO.File.Exists(scene.path), "Build scene missing on disk: " + scene.path);
        }
    }

    [TestCase("Move", "<Keyboard>/a")]
    [TestCase("Move", "<Keyboard>/d")]
    [TestCase("Jump", "<Keyboard>/space")]
    [TestCase("Attack1", "<Keyboard>/z")]
    [TestCase("Pause", "<Keyboard>/escape")]
    [TestCase("Pause", "<Keyboard>/p")]
    public void PlayerAction_HasDocumentedKeyboardBinding(string action, string path)
    {
        var inputAction = actions.asset.FindAction("Player/" + action, throwIfNotFound: true);
        bool bound = inputAction.bindings.Any(b => b.path == path);
        Assert.IsTrue(bound, action + " is not bound to " + path);
    }

    [TestCase("Jump")]
    [TestCase("Attack1")]
    [TestCase("Pause")]
    public void PlayerAction_HasGenericGamepadBinding(string action)
    {
        var inputAction = actions.asset.FindAction("Player/" + action, throwIfNotFound: true);
        bool generic = inputAction.bindings.Any(b => b.path != null && b.path.StartsWith("<Gamepad>/"));
        Assert.IsTrue(generic, action + " has no <Gamepad> binding, so only specific controller types can use it");
    }
}