
using UnityEngine;

public class WitherState : FlowerState
{
    public static WitherState Instance { get; } = new WitherState();

    private WitherState() { }

    public override void EnterState(FlowerCollectible flower)
    {
        flower.SetFlowerColor(
            new Color(0.1f, 0.1f, 0.1f, 1f)
        );
    }

    public override void UpdateState(FlowerCollectible flower)
    {
        flower.stateTimer += Time.deltaTime;

        if (flower.stateTimer >= 3f)
        {
            flower.ChangeState(DeadState.Instance);
        }
    }
}
