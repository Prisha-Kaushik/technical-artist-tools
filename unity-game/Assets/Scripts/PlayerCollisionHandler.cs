using UnityEngine;

public class PlayerCollisionHandler : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Enemy"))
        {
            // spawn particle handled by GameManager
            GameManager.Instance.PlayerHit(transform.position);
        }
    }
}