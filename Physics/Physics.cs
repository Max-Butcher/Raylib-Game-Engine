namespace Engine.Physics;

public static class Physics
{
    public enum PhysicsPhase
    {
        Forces = 0,
        Collision = 1
    }

    public readonly record struct PhysicsAction
    (
        Action action,
        PhysicsPhase phase = PhysicsPhase.Forces,
        int priority = 0
    );

    private static List<PhysicsAction> physicsActions = new();

    public static void AddPhysicsAction(Action action ,PhysicsPhase physicsPhase, int priority)
    {
        physicsActions.Add(new PhysicsAction(action, physicsPhase, priority));
    }

    public static void CalculateAndRun()
    {
        List<PhysicsAction> physicsQueue = physicsActions
            .OrderBy(p => p.phase)
            .ThenBy(p => p.priority)
            .ToList();

        foreach (PhysicsAction physicsAction in physicsQueue)
        {
            physicsAction.action.Invoke();
        }
    }
}
