
using UnityEngine;

public class FlowerCollectible : MonoBehaviour
{
    [Header("Flower Value")]
    [SerializeField] private int value = 1;

    public int Value
    {
        get { return value; }
        set { this.value = value; }
    }

    [Header("Flower Visuals")]
    [SerializeField] private GameObject plant1Prefab;
    [SerializeField] private GameObject flowerB0Prefab;

    private GameObject plant1Visual;
    private GameObject flowerB0Visual;
    private SpriteRenderer flowerRenderer;

    [Header("Growth")]
    public float tTime = 10f;
    public float t = 0f;

    [Header("State Timer")]
    public float stateTimer = 0f;

    private FlowerState currentState;

    public bool IsRipe => currentState == RipeState.Instance;

    private void Awake()
    {
        plant1Visual = Instantiate(plant1Prefab, transform, false);
        flowerB0Visual = Instantiate(flowerB0Prefab, transform, false);

        // Align both visuals
        plant1Visual.transform.localPosition = Vector3.zero;
        flowerB0Visual.transform.localPosition = Vector3.zero;

        plant1Visual.transform.localRotation = Quaternion.identity;
        flowerB0Visual.transform.localRotation = Quaternion.identity;

        // Find the flower's SpriteRenderer
        flowerRenderer = flowerB0Visual.GetComponentInChildren<SpriteRenderer>();

        // Hide both initially
        plant1Visual.SetActive(false);
        flowerB0Visual.SetActive(false);
    }

    private void Start()
    {
        ChangeState(GrowState.Instance);
    }

    private void Update()
    {
        currentState?.UpdateState(this);
    }

    public void ChangeState(FlowerState newState)
    {
        currentState = newState;
        stateTimer = 0f;

        currentState.EnterState(this);
    }

    public void ShowPlant1()
    {
        plant1Visual.SetActive(true);
        flowerB0Visual.SetActive(false);
    }

    public void ShowFlowerB0()
    {
        plant1Visual.SetActive(false);
        flowerB0Visual.SetActive(true);

        SetFlowerColor(Color.white);
    }

    public void SetFlowerColor(Color color)
    {
        if (flowerRenderer != null)
        {
            flowerRenderer.color = color;
        }
    }

    public float T
    {
        get { return t; }
        set { t = value; }
    }
}
