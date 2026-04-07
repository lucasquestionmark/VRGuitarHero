using UnityEngine;

public class LazyFollow : MonoBehaviour
{
    public Transform vrCamera; // Assign the Main Camera here
    public float heightOffset = -0.5f; // Adjust to chest height

    void Update()
    {
        // Follow position but keep it at chest height
        transform.position = new Vector3(vrCamera.position.x, vrCamera.position.y + heightOffset, vrCamera.position.z);

        // Copy only the Y rotation (turning left/right)
        Vector3 eulerRotation = new Vector3(0, vrCamera.eulerAngles.y, 0);
        transform.rotation = Quaternion.Euler(eulerRotation);
    }
}