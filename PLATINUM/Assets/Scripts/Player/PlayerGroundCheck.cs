using UnityEngine;

public class PlayerGroundCheck : MonoBehaviour
{
    PlayerMove playerMove;
    [SerializeField] private LayerMask targetLayer;

    private void Awake()
    {
        playerMove = GetComponentInParent<PlayerMove>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (playerMove == null)
        {
            Debug.Log("playerMove == null");
            return;
        }

        if (((1 << other.gameObject.layer) & targetLayer) != 0)
        {
            playerMove.GroundActivate();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (playerMove == null)
        {
            Debug.Log("playerMove == null");
            return;
        }

        if (((1 << other.gameObject.layer) & targetLayer) != 0)
        {
            playerMove.GroundDeactivate();
        }
    }
}
