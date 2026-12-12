using UnityEngine;

public class Controlls : MonoBehaviour
{
    [SerializeField] private SpriteRenderer _spriteRenderer;

    public bool FlipX
    {
        get
        {
            return _spriteRenderer.flipX;
        }
        set
        {
            _spriteRenderer.flipX = value;
        }
    }
}
