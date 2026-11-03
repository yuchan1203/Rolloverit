using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class RuntimeRegressionTests
{
    [TearDown]
    public void TearDown()
    {
        if (GameManager.Instance != null)
        {
            Object.DestroyImmediate(GameManager.Instance.gameObject);
        }
    }

    [Test]
    public void StageClearRequiresEveryItem()
    {
        GameManager gameManager = new GameObject("Stage Clear Rule Test").AddComponent<GameManager>();
        gameManager.SetupStage(new StageSetup { StageNumber = 1, MaxItem = 2, StarTime = 10f });

        Assert.That(gameManager.IsStageClearable(), Is.False);
        gameManager.GetItem();
        Assert.That(gameManager.IsStageClearable(), Is.False);
        gameManager.GetItem();
        Assert.That(gameManager.IsStageClearable(), Is.True);
    }

    [Test]
    public void FallRuleUsesTheLastGroundedHeight()
    {
        Assert.That(PlayerFallRules.IsFatal(5f, 15f), Is.False);
        Assert.That(PlayerFallRules.IsFatal(4.99f, 15f), Is.True);
    }

    [Test]
    public void GroundStaysWhileCrossingModuleSeam()
    {
        GroundContactTracker tracker = new GroundContactTracker();
        BoxCollider floorA = new GameObject("Floor A").AddComponent<BoxCollider>();
        BoxCollider floorB = new GameObject("Floor B").AddComponent<BoxCollider>();

        tracker.Enter(floorA);
        tracker.Enter(floorB);
        tracker.Exit(floorA);
        Assert.That(tracker.IsGrounded, Is.True);

        floorB.gameObject.SetActive(false);
        Assert.That(tracker.IsGrounded, Is.False);

        Object.DestroyImmediate(floorA.gameObject);
        Object.DestroyImmediate(floorB.gameObject);
    }

    [Test]
    public void SpeedCapKeepsVerticalVelocity()
    {
        Vector3 clamped = PlayerMoveRules.ClampHorizontal(new Vector3(30f, -7f, 40f), 10f);

        Assert.That(new Vector2(clamped.x, clamped.z).magnitude, Is.EqualTo(10f).Within(0.001f));
        Assert.That(clamped.y, Is.EqualTo(-7f));
        Assert.That(PlayerMoveRules.ClampHorizontal(new Vector3(3f, 1f, 4f), 10f), Is.EqualTo(new Vector3(3f, 1f, 4f)));
    }

    [Test]
    public void InitialCloudSyncBlocksQueuedUpload()
    {
        Assert.That(CloudTransferRules.CanStartUpload(false, true, false, true, true, true), Is.False);
        Assert.That(CloudTransferRules.CanStartUpload(true, false, false, true, true, true), Is.True);
    }

    [Test]
    public void AuthenticationFailureRetriesOnlyOnce()
    {
        Assert.That(CloudTransferRules.ShouldRetryAuthentication(0, "다시 로그인하세요"), Is.True);
        Assert.That(CloudTransferRules.ShouldRetryAuthentication(1, "다시 로그인하세요"), Is.False);
        Assert.That(CloudTransferRules.ShouldRetryAuthentication(0, "클라우드 저장 실패"), Is.False);
    }

    [Test]
    public void StageBuilderCleansPartialBuild()
    {
        StageDefinition definition = ScriptableObject.CreateInstance<StageDefinition>();
        StageModuleLibrary library = ScriptableObject.CreateInstance<StageModuleLibrary>();
        StageModuleData validData = ScriptableObject.CreateInstance<StageModuleData>();
        GameObject prefab = new GameObject("Valid Module Prefab");
        StageModule module = prefab.AddComponent<StageModule>();
        Transform entry = new GameObject("Entry").transform;
        Transform exit = new GameObject("Exit").transform;
        entry.SetParent(prefab.transform);
        exit.SetParent(prefab.transform);
        SetPrivateField(module, "entry", entry);
        SetPrivateField(module, "exit", exit);
        validData.moduleId = 1;
        validData.displayName = "Valid";
        validData.prefab = prefab;
        definition.moduleIds = new[] { 1, 999 };
        library.modules = new[] { validData };
        GameObject created = null;

        StageBuilder.Result result = StageBuilder.Build(definition, library, null, (source, parent) =>
        {
            created = Object.Instantiate(source, parent);
            return created;
        });

        Assert.That(result.Success, Is.False);
        Assert.That(result.ModuleRoots, Is.Empty);
        Assert.That(created == null, Is.True);
        Object.DestroyImmediate(prefab);
        Object.DestroyImmediate(validData);
        Object.DestroyImmediate(library);
        Object.DestroyImmediate(definition);
    }

    private static void SetPrivateField(object target, string fieldName, object value)
    {
        FieldInfo field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.That(field, Is.Not.Null);
        field.SetValue(target, value);
    }
}
