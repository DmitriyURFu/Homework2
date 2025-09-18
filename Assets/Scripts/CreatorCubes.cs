using UnityEngine;

public class CreatorCubes : MonoBehaviour
{
    [SerializeField] private Transform pointToRotate;
    [SerializeField] private GameObject modelCube;
    [SerializeField] private int countCube;
    [SerializeField] private int radius;
    void Awake()
    {
        var deltaAngle = 360f / countCube;
        for (var i = 0; i < countCube; i += 1)
        {
            var angleCube = i * deltaAngle * Mathf.Deg2Rad;
            var position = new Vector3(Mathf.Cos(angleCube) * radius, 0f, Mathf.Sin(angleCube) * radius);
            var newCube = Instantiate(modelCube, position, Quaternion.identity);
            newCube.transform.SetParent(pointToRotate, false);
        }
    }
}
