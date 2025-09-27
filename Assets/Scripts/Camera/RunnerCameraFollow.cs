using UnityEngine;

public class RunnerCameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3.5f, -6f);
    public float followLerp = 6f;
    public float lookLerp = 10f;

    private void LateUpdate()
    {
        if (target != null)
        {
            Vector3 wantedPos = target.position + offset;
            transform.position = Vector3.Lerp(transform.position, wantedPos, followLerp * Time.deltaTime);

            Quaternion wantedRot = Quaternion.LookRotation(target.position - transform.position, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, wantedRot, lookLerp * Time.deltaTime);
        }
    }
}
