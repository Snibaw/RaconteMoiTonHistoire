using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

[RequireComponent(typeof(GridLayoutGroup))]
public class ScalableGridLayoutGroup : MonoBehaviour
{
    public float referenceWidth = 1000f;
    public bool autoUpdate = true;

    private GridLayoutGroup grid;
    private RectTransform rectTransform;
    
    private Vector2 originalCellSize;
    private Vector2 originalSpacing;

    private void Awake()
    {
        grid = GetComponent<GridLayoutGroup>();
        rectTransform = GetComponent<RectTransform>();
    }

    private void Start()
    {
        originalCellSize = grid.cellSize;
        originalSpacing = grid.spacing;
        UpdateScale();
    }

    private void Update()
    {
        if (autoUpdate)
            UpdateScale();
    }
    
    public void UpdateScale()
    {
        float currentWidth = rectTransform.rect.width;
        float scale = currentWidth / referenceWidth;

        grid.cellSize = originalCellSize * scale;
        grid.spacing = originalSpacing * scale;
    }

    [ContextMenu("Debug Current Width")]
    public void DebugCurrentWidth()
    {
        if (rectTransform == null)
            rectTransform = GetComponent<RectTransform>();

        Debug.Log($"[ScalableGridLayoutGroup] Largeur actuelle : {rectTransform.rect.width}");
    }
}
