using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] Transform destination;
    [SerializeField] bool faceDownOnTeleport = true;

    public void Teleport(PlayerController player)
    {
        Vector3 p = destination.position;
        p.x = Mathf.Floor(p.x) + 0.5f;
        p.y = Mathf.Floor(p.y + player.feetOffset.y) + 0.5f - player.feetOffset.y;
        player.transform.position = p;

        if (faceDownOnTeleport)
            player.FaceDown();
    }
}