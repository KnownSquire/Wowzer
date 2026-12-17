using UnityEngine;

public class RipeState : FlowerState
{
    public static RipeState Instance { get; } = new RipeState();

    private RipeState() { }

    public override void EnterState(FlowerCollectible flower)
    {
        flower.ShowFlowerB0();
    }

    public override void UpdateState(FlowerCollectible flower)
    {
        flower.stateTimer += Time.deltaTime;

        if (flower.stateTimer >= 10f)
        {
            flower.ChangeState(WitherState.Instance);
        }
    }
}