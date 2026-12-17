
using UnityEngine;

public class GrowState : FlowerState
{
    public static GrowState Instance { get; } = new GrowState();

    private GrowState() { }

    public override void EnterState(FlowerCollectible flower)
    {
        flower.T = 0f;
        flower.ShowPlant1();
    }

    public override void UpdateState(FlowerCollectible flower)
    {
        flower.T += Time.deltaTime;

        if (flower.T >= flower.tTime)
        {
            flower.ChangeState(RipeState.Instance);
        }
    }
}
