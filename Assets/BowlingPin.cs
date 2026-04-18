using UnityEngine;

public class BowlingPin : MonoBehaviour
{
    private Vector3 posicionInicial;
    private Quaternion rotacionInicial;
    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    public bool EstaCaido()
    {
        return Vector3.Angle(transform.up, Vector3.up) > 20f;
    }

    public void Resetear()
    {
        transform.position = posicionInicial;
        transform.rotation = rotacionInicial;

        rb.velocity = Vector3.zero;       
        rb.angularVelocity = Vector3.zero;
    }
}