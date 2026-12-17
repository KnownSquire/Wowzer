using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int totalFlowers = 0;
    public Player player;

    

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnItemCollected += AddFlowers;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnItemCollected -= AddFlowers;
        }
    }


    public void AddFlowers(FlowerCollectible flower)
    {
        totalFlowers += flower.Value;

        Debug.Log("Total Flowers: " + totalFlowers);
    }
}
