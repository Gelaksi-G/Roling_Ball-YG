
using UnityEngine;

public class Rotator : MonoBehaviour
{
    public float RotateSpeed;
    void FixedUpdate ()
    {
        float Rot = Input.GetAxis("Horizontal") * RotateSpeed;
        float angle = transform.eulerAngles.z;
        transform.Rotate(0, 0, Rot * -1f * Time.deltaTime);
    }
}
