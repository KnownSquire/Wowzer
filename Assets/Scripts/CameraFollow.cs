using UnityEngine;

public class CameraFollow : MonoBehaviour
{

    public Transform player;
    public float smoothSpeed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        Vector3 targetPosition = new Vector3(player.position.x, player.position.y, transform.position.z);

        float smooth = 1f - Mathf.Exp(-smoothSpeed * Time.deltaTime);

        transform.position = Vector3.Lerp(transform.position, targetPosition, smooth);
    }
}
