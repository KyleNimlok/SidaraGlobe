using System.Collections;
using TMPro;
using UnityEngine;
using Vuplex.WebView;

public class WebBrowserController : MonoBehaviour
{
    public CanvasWebViewPrefab canvasWebViewPrefab;
    public TextMeshProUGUI browserWindowTitle;

    bool loadURLOnEnable = true;
    string urlToLoad = "https://nimlok.co.uk/Contact";

    public OSKExtension onScreenKeyboard;

    private void LoadURL(string url){
        canvasWebViewPrefab.WebView.LoadUrl(url);
    }

    public void OpenURL(string url){
        
        loadURLOnEnable = true;
        urlToLoad = url;
        gameObject.SetActive(true);
    }

    public void BrowserBack(){
        canvasWebViewPrefab.WebView.GoBack();
    }

    public void CloseWindow(){
        gameObject.SetActive(false);
    }

    void OnEnable(){
        StartCoroutine(initialise());
    }

    void OnDisable(){
         canvasWebViewPrefab.WebView.TitleChanged -= OnTitleChanged;
         canvasWebViewPrefab.WebView.FocusedInputFieldChanged -= OnFocusedInputFieldChanged;
    }

    IEnumerator initialise(){
        while(canvasWebViewPrefab.WebView == null){
            yield return new WaitForEndOfFrame();
        }
        while(!canvasWebViewPrefab.WebView.IsInitialized){
            yield return new WaitForEndOfFrame();
        }
        canvasWebViewPrefab.WebView.StopLoad();

        canvasWebViewPrefab.WebView.TitleChanged += OnTitleChanged;
        canvasWebViewPrefab.WebView.FocusedInputFieldChanged += OnFocusedInputFieldChanged;

        if (loadURLOnEnable) LoadURL(urlToLoad);
        browserWindowTitle.text = canvasWebViewPrefab.WebView.Title;
    }

    private void OnFocusedInputFieldChanged(object sender, FocusedInputFieldChangedEventArgs e)
    {
        if (e.Type == FocusedInputFieldType.Text){
            onScreenKeyboard.ShowVirtualKeyboard();
        }
    }

    public void ReceiveInput(string input){
        canvasWebViewPrefab.WebView.SendKey(input);

    }

    private void OnTitleChanged(object sender, EventArgs<string> e)
    {
        browserWindowTitle.text = canvasWebViewPrefab.WebView.Title;
    }

}
