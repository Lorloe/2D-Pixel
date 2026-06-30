using UnityEngine;

public class GrapeForm : MonoBehaviour
{
    private SpriteRenderer[] spriteRenderers;
    private bool isRevealed;

    private void Awake()
    {
        spriteRenderers = GetComponentsInChildren<SpriteRenderer>(true);
    }

    private void OnEnable()
    {
        SetVisible(isRevealed);
    }

    private void OnDisable()
    {
        SetVisible(isRevealed);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsPlayerAttack(other))
        {
            return;
        }

        Reveal();
    }

    private bool IsPlayerAttack(Collider2D other)
    {
        if (other.GetComponent<DamageSource>() || other.GetComponentInParent<DamageSource>())
        {
            return true;
        }

        Projectile projectile = other.GetComponent<Projectile>() ?? other.GetComponentInParent<Projectile>();
        if (projectile != null && !projectile.IsEnemyProjectile)
        {
            return true;
        }

        return other.GetComponent<MagicLaser>() || other.GetComponentInParent<MagicLaser>();
    }

    private void Reveal()
    {
        if (isRevealed)
        {
            return;
        }

        isRevealed = true;
        SetVisible(true);
    }

    private void SetVisible(bool isVisible)
    {
        if (spriteRenderers == null)
        {
            return;
        }

        for (int i = 0; i < spriteRenderers.Length; i++)
        {
            if (spriteRenderers[i])
            {
                spriteRenderers[i].enabled = isVisible;
            }
        }
    }
}
