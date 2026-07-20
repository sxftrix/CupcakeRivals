using UnityEngine;

public class GoldenCupcakeTimeout : MonoBehaviour
{
    public float lifetime = 4f;
    void Start()
    {
        Destroy(gameObject, lifetime);
    }
}