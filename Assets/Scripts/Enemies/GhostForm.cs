using System.Collections;
using UnityEngine;

public class GhostForm : MonoBehaviour
{
    [SerializeField] private SpriteRenderer ghostSpriteRenderer;
    [SerializeField] private float invisibilityDuration = 30f;
    [SerializeField] private float cooldownDuration = 10f;

    private Coroutine invisibilityRoutine;

    private void Awake()
    {
        if (!ghostSpriteRenderer)
        {
            ghostSpriteRenderer = GetComponent<SpriteRenderer>();
        }
    }

    private void OnEnable()
    {
        invisibilityRoutine = StartCoroutine(InvisibilityRoutine());
    }

    private void OnDisable()
    {
        if (invisibilityRoutine != null)
        {
            StopCoroutine(invisibilityRoutine);
            invisibilityRoutine = null;
        }

        SetInvisible(false);
    }

    private IEnumerator InvisibilityRoutine()
    {
        // Ghost stays visible first, then cloaks after cooldown.
        while (true)
        {
            yield return new WaitForSeconds(cooldownDuration);
            SetInvisible(true);

            yield return new WaitForSeconds(invisibilityDuration);
            SetInvisible(false);
        }
    }

    private void SetInvisible(bool isInvisible)
    {
        if (!ghostSpriteRenderer)
        {
            return;
        }

        ghostSpriteRenderer.enabled = !isInvisible;
    }
}
