using UnityEngine;

public class Weed : WorldObject, IDamagable
{
    [SerializeField] private Sprite _healthySprite;
    [SerializeField] private Sprite _damagedSprite;

    [SerializeField] private int _maxHitPoints;
    [SerializeField] private int _breakPoint; // Damage amount when need to change sprite
    [SerializeField] private SpriteRenderer _spriteRenderer;

    private int _damageTaken;

    public int MaxHitPoints { get => _maxHitPoints; }

    public void TakeDamage(int amount)
    {
        _damageTaken += amount;

        if (_damageTaken >= _breakPoint)
        {
            _spriteRenderer.sprite = _damagedSprite;
        }

        if (_damageTaken >= _maxHitPoints)
        {
            Remove();

            // return new InteractionResult(true);
        }

        // return InteractionResult.Default;
    }

    public void ResetDamage()
    {
        _damageTaken = 0;

        _spriteRenderer.sprite = _healthySprite;
    }

}
