using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField]
    private float smooth = 10f;
    private Transform target;


    private void LateUpdate()
    {
        if (target == null) return;
        FollowPlayer();
    }

    private void FollowPlayer()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Lerp(pos.x, target.position.x, smooth * Time.deltaTime);
        pos.y = Mathf.Lerp(pos.y, target.position.y, smooth * Time.deltaTime);
        transform.position = pos;
    }

    public void SetTarget(Transform t)
    {
        target = t;
    }
}
