using UnityEngine;

public class Billboard : MonoBehaviour
{
    [SerializeField] Vector3 rotationOffset;
    void Update()
    {
        transform.LookAt(Camera.main.transform);
        transform.Rotate(rotationOffset);
    }
}
