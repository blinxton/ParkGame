using UnityEngine;
using System.Collections;

public class Hole : MonoBehaviour
{
    public Transform ballStart;
    public float resetDelay = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            StartCoroutine(ResetBall(other.gameObject));
        }
    }

    IEnumerator ResetBall(GameObject ball)
    {
        yield return new WaitForSeconds(resetDelay);

        ball.transform.position = ballStart.position;
    }
}