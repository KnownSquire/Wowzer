
public class DeadState : FlowerState
{
    public static DeadState Instance { get; } = new DeadState();

    private DeadState() { }

    public override void EnterState(FlowerCollectible flower)
    {
        UnityEngine.Object.Destroy(flower.gameObject);
    }

    public override void UpdateState(FlowerCollectible flower)
    {
        // Nothing happens because the flower is dead.
    }
}
