using System.Collections.Generic;
using AYellowpaper.SerializedCollections;
using UnityEngine;
public class CubeRotation : MonoBehaviour
{
    [SerializeField] private float speed;
    [SerializeField] private SerializedDictionary<string, bool> vectorRotation;

    void FixedUpdate()
    {
        var RotationX = (vectorRotation["X"] ? 1 : 0) * speed;
        var RotationY = (vectorRotation["Y"] ? 1 : 0) * speed;
        var RotationZ = (vectorRotation["Z"] ? 1 : 0) * speed;
        transform.Rotate(new Vector3(RotationX, RotationY, RotationZ));
    }
}
