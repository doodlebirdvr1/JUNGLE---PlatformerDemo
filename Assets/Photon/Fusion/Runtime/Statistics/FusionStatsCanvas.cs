namespace Fusion.Statistics {
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
  
  /// <summary>
  /// The side to attach the statistics panel anchor.
  /// </summary>
  public enum CanvasAnchor {TopLeft, TopRight}

  
  public class FusionStatsCanvas : MonoBehaviour
  {
    [Header("General References")]
    [SerializeField] private Canvas _canvas;
    [SerializeField] private CanvasScaler _canvasScaler;
    [SerializeField] private RectTransform _canvasPanel;

    [Space] [Header("Panel References")] 
    [SerializeField] private RectTransform _contentPanel;
    [SerializeField] private RectTransform _contentContainer;
    
    private CanvasAnchor _anchor;
    
    private static int _statsCanvasActiveCount = 0;

    internal void SetupStatsCanvas(FusionStatistics fusionStatistics, CanvasAnchor canvasAnchor, UnityAction closeButtonAction) {
      _anchor = canvasAnchor;
      _canvasPanel.anchoredPosition = GetDefinedAnchorPosition();
      var maxOffsetMultiplier = Mathf.Min(_statsCanvasActiveCount, 3);
      _canvasPanel.anchoredPosition += Vector2.down * (FusionStatisticsHelper.DEFAULT_HEADER_HEIGHT * maxOffsetMultiplier);
    }
    public void SnapPanelBackToOriginPos() {
      _canvasPanel.anchoredPosition = GetDefinedAnchorPosition();
    }

    private void SetContentPanelHeight(float value) {
      if (value < FusionStatisticsHelper.DEFAULT_GRAPH_HEIGHT) {
        value = FusionStatisticsHelper.DEFAULT_GRAPH_HEIGHT;
      }else {
        var maxHeight = Screen.height / _canvas.scaleFactor - 2 * FusionStatisticsHelper.DEFAULT_HEADER_HEIGHT;
        if (value > maxHeight) {
          value = maxHeight;
        }
      }
      
      _contentPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, value);
      _contentPanel.gameObject.SetActive(false);
      _contentPanel.gameObject.SetActive(true);
    }

    private void AdaptContentHeightToGraphs() {
      var neededHeight = 0f;
      for (int i = 0; i < _contentContainer.childCount; i++) {
        neededHeight += ((RectTransform)_contentContainer.GetChild(i)).sizeDelta.y + 10; // +10 spacing
      }
      
      float maxHeight = Screen.height / _canvas.scaleFactor - 2 * FusionStatisticsHelper.DEFAULT_HEADER_HEIGHT;

      if (neededHeight > maxHeight) {
        neededHeight = maxHeight;
      }
      if (neededHeight < FusionStatisticsHelper.DEFAULT_GRAPH_HEIGHT) {
        neededHeight = FusionStatisticsHelper.DEFAULT_GRAPH_HEIGHT;
      }

      SetContentPanelHeight(neededHeight);
    }

    private void OnEnable() {
      _statsCanvasActiveCount++;
    }

    private void OnDisable() {
      _statsCanvasActiveCount--;
    }

    public void SetCanvasAnchor(CanvasAnchor anchor) {
      _anchor = anchor;
      SnapPanelBackToOriginPos();
    }
    
    private Vector2 GetDefinedAnchorPosition() {
      var refRes = _canvasScaler.referenceResolution;
      switch (_anchor) {
        case CanvasAnchor.TopRight:
          return refRes * .5f - Vector2.right * (_canvasPanel.sizeDelta.x * .5f);
        case CanvasAnchor.TopLeft:
          refRes.x *= -1;
          return refRes * .5f + Vector2.right * (_canvasPanel.sizeDelta.x * .5f);
        default:
          return Vector2.zero;
      }
    }
  }
}