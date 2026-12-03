using UnityEngine;

// Put on the camera (or an empty parent of it). Only changes localPosition.
public class HeadBobSimple : MonoBehaviour
{
    public Transform player;      // the moving player root
    public float speed = 12f;     // bob rate
    public float amount = 0.05f;  // bob height

    Vector3 restPos;
    Vector3 lastPos;
    float t;

    void Start()
    {
        if (!player) player = transform.root;
        restPos = transform.localPosition;
        lastPos = player.position;
    }

    void LateUpdate()
    {
        Vector3 d = player.position - lastPos;
        d.y = 0;
        bool moving = d.magnitude / Time.deltaTime > 0.1f;
        lastPos = player.position;

        if (moving) t += Time.deltaTime * speed;

        float y = moving ? Mathf.Sin(t) * amount : 0f;
        Vector3 target = restPos + Vector3.up * y;
        transform.localPosition = Vector3.Lerp(transform.localPosition, target, Time.deltaTime * 10f);
    }
}
