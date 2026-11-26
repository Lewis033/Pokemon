using System.Collections;
using UnityEngine;

public class Portal : MonoBehaviour
{
    [SerializeField] Transform destination;
    [SerializeField] bool faceDownOnTeleport = true;
    [SerializeField] FadeController fadeController;
    [SerializeField] GameController gameController;

    bool isTeleporting;

    public void Teleport(PlayerController player)
    {
        if (!isTeleporting)
            StartCoroutine(TeleportRoutine(player));
    }

    IEnumerator TeleportRoutine(PlayerController player)
    {
        isTeleporting = true;
        gameController.BeginTransition();

        yield return fadeController.Fade(1f);

        player.StopMoving();

        Vector3 p = destination.position;
        p.x = Mathf.Floor(p.x) + 0.5f;
        p.y = Mathf.Floor(p.y + player.feetOffset.y) + 0.5f - player.feetOffset.y;

        player.transform.position = p;

        if (faceDownOnTeleport)
            player.FaceDown();

        yield return fadeController.Fade(0f);

        gameController.EndTransition();
        isTeleporting = false;
    }
}