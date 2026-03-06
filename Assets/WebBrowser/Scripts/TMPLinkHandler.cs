using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(TextMeshProUGUI))]
public class TMPLinkHandler : MonoBehaviour, IPointerClickHandler
{
    private TextMeshProUGUI _tmpTextBox;
    private Canvas _canvasToCheck;
    [SerializeField] private Camera cameraToUse;

    [SerializeField] private WebBrowserController webBrowserController;

    private void Awake()
    {
        if (cameraToUse == null) cameraToUse = Camera.main;
        _tmpTextBox = GetComponent<TextMeshProUGUI>();
        _canvasToCheck = GetComponentInParent<Canvas>();

        if (_canvasToCheck.renderMode == RenderMode.ScreenSpaceOverlay)
            cameraToUse = null;
        else
            cameraToUse = _canvasToCheck.worldCamera;
    }
    

    public void OnPointerClick(PointerEventData eventData)
    {
        Vector3 mousePosition = new Vector3(eventData.position.x, eventData.position.y, 0);

        var linkTaggedText = TMP_TextUtilities.FindIntersectingLink(_tmpTextBox, mousePosition, cameraToUse);
        
        if (linkTaggedText != -1)
        {
            TMP_LinkInfo linkInfo = _tmpTextBox.textInfo.linkInfo[linkTaggedText];
            if (webBrowserController == null) webBrowserController = FindFirstObjectByType<WebBrowserController>();
            webBrowserController.OpenURL(linkInfo.GetLinkID());
            
        }
    }

    void Reset(){
        cameraToUse = Camera.main;
        webBrowserController = FindFirstObjectByType<WebBrowserController>();
    }
}
