using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(ScrollRect))]
public class LoopGridScrollRect : MonoBehaviour
{
    [Header("格子配置")] public GameObject cellPrefab;
    public float cellWidth = 128f;
    public float cellHeight = 128f;
    public float spacingX = 14f;
    public float spacingY = 14f;
    public int columns = 7;
    public float paddingLeft = 2f;
    public float paddingTop = 2f;
    public int bufferRows = 1;

    private class CellItem
    {
        public GameObject go;
        public RectTransform rect;
        public UIReferenceCollector collector;
    }

    private ScrollRect _scrollRect;
    private RectTransform _viewport;
    private RectTransform _content;

    private int _totalCount;
    private int _lastStartRow = -1;
    private int _lastEndRow = -1;

    private readonly Dictionary<int, CellItem> _activeCells = new Dictionary<int, CellItem>();
    private readonly Stack<CellItem> _pool = new Stack<CellItem>();
    private readonly List<int> _recycleKeys = new List<int>();
    private Action<int, UIReferenceCollector> _onRefreshCell;


    public void Init(Action<int, UIReferenceCollector> onRefresh)
    {
        _scrollRect = GetComponent<ScrollRect>();
        _content = _scrollRect.content;
        _viewport = _scrollRect.viewport != null
            ? _scrollRect.viewport
            : _scrollRect.GetComponent<RectTransform>();
        _onRefreshCell = onRefresh;

        _scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
        _scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
    }

    public void SetTotalCount(int count)
    {
        _totalCount = Mathf.Max(0, count);
        int totalRows = _totalCount > 0 ? Mathf.CeilToInt((float)_totalCount / columns) : 0;
        float totalHeight = totalRows > 0
            ? paddingTop * 2f + totalRows * cellHeight + (totalRows - 1) * spacingY
            : 0f;

        _content.sizeDelta = new Vector2(_content.sizeDelta.x, totalHeight);
        UpdateVisibleCells(true);
    }

    public void Clear()
    {
        if (_scrollRect != null)
            _scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);

        _onRefreshCell = null;
        _totalCount = 0;
        _lastStartRow = -1;
        _lastEndRow = -1;
    }

    private void OnDestroy() => Clear();

    private void OnScrollValueChanged(Vector2 _) => UpdateVisibleCells(false);

    private void UpdateVisibleCells(bool forceRefresh)
    {
        if (_content == null || _viewport == null) return;
        if (_totalCount == 0)
        {
            RecycleOutOfRange(-1, -1);
            _lastStartRow = -1;
            _lastEndRow = -1;
            return;
        }

        float rowHeight = cellHeight + spacingY;

        int totalRows = Mathf.CeilToInt((float)_totalCount / columns);

        float scrollY = Mathf.Max(0f, _content.anchoredPosition.y - paddingTop);

        float viewHeight = _viewport.rect.height;

        int startRow = Mathf.Clamp(Mathf.FloorToInt(scrollY / rowHeight) - bufferRows, 0, totalRows - 1);

        int endRow = Mathf.Clamp(Mathf.FloorToInt((scrollY + viewHeight) / rowHeight) + bufferRows, 0, totalRows - 1);

        if (!forceRefresh && startRow == _lastStartRow && endRow == _lastEndRow)
            return;

        _lastStartRow = startRow;
        _lastEndRow = endRow;

        int startIdx = startRow * columns;
        int endIdx = Mathf.Min((endRow + 1) * columns - 1, _totalCount - 1);

        RecycleOutOfRange(startIdx, endIdx);
        SpawnVisibleCells(startIdx, endIdx, forceRefresh);
    }

    private void RecycleOutOfRange(int startIdx, int endIdx)
    {
        _recycleKeys.Clear();
        foreach (var kv in _activeCells)
        {
            if(kv.Key < startIdx || kv.Key > endIdx)
                _recycleKeys.Add(kv.Key);
        }

        for (int i = 0; i < _recycleKeys.Count; i++)
        {
            int key = _recycleKeys[i];
            CellItem item = _activeCells[key];
            _activeCells.Remove(key);
            item.go.SetActive(false);
            _pool.Push(item);
        }
        
    }

    private void SpawnVisibleCells(int startIdx, int endIdx, bool forceRefresh)
    {
        float stepX = cellWidth + spacingX;
        float stepY = cellHeight + spacingY;

        for (int idx = startIdx; idx <= endIdx; idx++)
        {
            if (_activeCells.TryGetValue(idx, out CellItem existing))
            {
                if(forceRefresh) _onRefreshCell?.Invoke(idx + 1, existing.collector);
                continue;
            }

            CellItem item = GetOrCreateCell();

            int row = idx / columns;
            int col = idx % columns;

            item.rect.anchoredPosition = new Vector2(paddingLeft + col * stepX, -(paddingTop + row * stepY));

            _activeCells[idx] = item;
            _onRefreshCell?.Invoke(idx + 1, item.collector);

        }

    }

    private CellItem GetOrCreateCell()
    {
        if (_pool.Count > 0)
        {
            CellItem reused = _pool.Pop();
            reused.go.SetActive(true);
            return reused;
        }

        GameObject go = Instantiate(cellPrefab, _content, false);
        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.sizeDelta = new Vector2(cellWidth, cellHeight);


        return new CellItem
        {
            go = go,
            rect = rect,
            collector = go.GetComponent<UIReferenceCollector>()
        };
        
    }
}