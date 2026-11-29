
using UnityEngine;
using System.Collections;

public class HandShakeAnimation : MonoBehaviour
{
    public RectTransform playerHand;
    public RectTransform computerHand;

    public IEnumerator ShakeHands()
    {
        Vector2 playerStart = playerHand.anchoredPosition;
        Vector2 computerStart = computerHand.anchoredPosition;

        for (int i = 0; i < 3; i++)
        {
            yield return MoveHands(
                playerStart + Vector2.up * 30f,
                computerStart + Vector2.up * 30f,
                0.2f
            );

            yield return MoveHands(
                playerStart,
                computerStart,
                0.2f
            );
        }
    }

    private IEnumerator MoveHands(
        Vector2 playerTarget,
        Vector2 computerTarget,
        float duration)
    {
        Vector2 playerFrom = playerHand.anchoredPosition;
        Vector2 computerFrom = computerHand.anchoredPosition;

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            t = t * t * (3f - 2f * t);

            playerHand.anchoredPosition =
                Vector2.Lerp(playerFrom, playerTarget, t);

            computerHand.anchoredPosition =
                Vector2.Lerp(computerFrom, computerTarget, t);

            yield return null;
        }

        playerHand.anchoredPosition = playerTarget;
        computerHand.anchoredPosition = computerTarget;
    }
}
