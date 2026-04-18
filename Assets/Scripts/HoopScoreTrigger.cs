using UnityEngine;

public class HoopScoreTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            if (ScoreManager.Instance != null)
            {
                ScoreManager.Instance.Add(2);
            }
        }
    }
}

