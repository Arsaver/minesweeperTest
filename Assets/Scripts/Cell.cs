using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System;

[RequireComponent(typeof(Image))]
public class Cell : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Image renderer;

    public Vector2Int GridPosition { get; private set; }
    public event Action<Vector2Int, bool> OnCellClicked;

    public void Init(Vector2Int position, Sprite defaultSprite)
    {
        GridPosition = position;
        if (renderer == null) renderer = GetComponent<Image>();
        UpdateSprite(defaultSprite);
    }

    public void UpdateSprite(Sprite sprite)
    {
        renderer.sprite = sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        bool isLeftClick = eventData.button == PointerEventData.InputButton.Left;
        OnCellClicked?.Invoke(GridPosition, isLeftClick);
    }
}