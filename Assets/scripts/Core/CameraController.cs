using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Follow Player")]
    [SerializeField] private float aheadDistance;
    [SerializeField] private float cameraSpeed;

    [Header("Room Camera")]
    [SerializeField] private float speed;

    private Transform player;
    private float lookAhead;
    private float currentPosX;

    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        // Smoothrr look ahead based on player facing direction
        lookAhead = Mathf.Lerp(lookAhead, aheadDistance * player.localScale.x, Time.deltaTime * cameraSpeed);
        transform.position = new Vector3(player.position.x + lookAhead, transform.position.y, transform.position.z);
    }

    public void MoveToNewRoom(Transform _newRoom)
    {
        currentPosX = _newRoom.position.x;
    }
}