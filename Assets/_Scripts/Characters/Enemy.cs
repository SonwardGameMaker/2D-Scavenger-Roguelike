using UnityEngine;

public class Enemy : MonoBehaviour, IGridEntity
{
    [SerializeField] private Controlls _controlls;

    public GameObject GameObject { get => gameObject; }
    public Controlls Controlls { get => _controlls; }
}
