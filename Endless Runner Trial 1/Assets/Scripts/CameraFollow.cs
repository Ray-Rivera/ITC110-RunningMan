using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] public Vector3 offset = new Vector3(3f, 0, -10f);
    [SerializeField] private float damping;
    public Transform target;
    private Vector3 velocity = Vector3.zero;

    private void Start()
    {
        GameObject Player = GameObject.FindWithTag("Player");
        if (Player != null)
        {
            target = Player.transform;
        }

    }
    private void FixedUpdate()
    {
        Vector3 targetPosition = target.position + offset;
        targetPosition.z = transform.position.z;

        transform.position = Vector3.SmoothDamp(transform.position,
            targetPosition, ref velocity, damping);
    }
}