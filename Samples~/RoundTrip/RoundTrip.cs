using BinaryFlow;
using UnityEngine;

public class RoundTrip : MonoBehaviour
{
    void Start()
    {
        var data = BinarySerializer.Serialize(transform.position);
        Debug.Log(BinarySerializer.Deserialize<Vector3>(data));
    }
}
