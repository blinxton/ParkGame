using UnityEngine;

public class GolfClub : MonoBehaviour
{
    public float hitMultiplier = 1.5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            Rigidbody ballRb = collision.gameObject.GetComponent<Rigidbody>();

            Vector3 velocity = GetComponent<Rigidbody>().velocity;
            ballRb.AddForce(velocity * hitMultiplier, ForceMode.Impulse);
        }
    }
}