using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    private void LateUpdate() => transform.LookAt(target);
}
