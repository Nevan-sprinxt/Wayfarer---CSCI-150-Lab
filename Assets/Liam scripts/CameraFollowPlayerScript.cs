using UnityEngine;

public class CameraFollowPlayerScript : MonoBehaviour
{
    public Transform target;      // Drag your player here
    public Vector3 offset;        // Camera distance from the player
    public float smoothTime = 0.25f; // Time taken to catch up to the player

    private Vector3 velocity = Vector3.zero;
    //Camera limits
    [SerializeField]
    float leftLimit;
    [SerializeField]
    float rightLimit;
    [SerializeField]
    float bottomLimit;
    [SerializeField]
    float topLimit;

    //Limits for teleporting
    [SerializeField]
    float leftTeleLimit;
    [SerializeField]
    float rightTeleLimit;
    [SerializeField]
    float bottomTeleLimit;
    [SerializeField]
    float topTeleLimit;

    [SerializeField]
    Vector3 TelePoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       target = Player.Instance.transform;
    }

    // Update is called once per frame

    void Update()
    {
        if ((target.position.x< leftTeleLimit || target.position.x > rightTeleLimit) || (target.position.y< bottomTeleLimit || target.position.y > topTeleLimit))
        {
            target.position = TelePoint;
                //new Vector3((leftLimit + rightLimit) / 2,(topLimit + bottomLimit) / 2, 0);
        }
    if (target != null)
         {
             // Calculate desired position
         Vector3 targetPosition = target.position + offset;

             // Smoothly move the camera to that position
         transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref velocity, smoothTime);
         }
        transform.position = new Vector3
            (
                //https://www.youtube.com/watch?v=05VX2N9_2_4 used this video to figure this out
                //Clamp is a way to put a min and a max on a value
                Mathf.Clamp(transform.position.x, leftLimit, rightLimit),
                Mathf.Clamp(transform.position.y, bottomLimit, topLimit),
                transform.position.z//We aren't messing with the z value
            );
    }
}
