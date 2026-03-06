using DG.Tweening.Core;
using Nimlok.Keyboard;
using Nimlok.Keyboard.Key;
using Sirenix.Utilities;

public class OSKExtension : OnScreenKeyboard
{
    public WebBrowserController webBrowserController;
    public ABSAnimationComponent showTweenBrowser;

    private void Start()
    {
        AssignKeyboard();
    }

    private void AssignKeyboard()
        {
            foreach (var baseKey in GetKeys)
            {
                if (!baseKey.GetType().IsCastableTo(typeof(TextMeshKey))) 
                    continue;
                
                var textKey = (TextMeshKey)baseKey;
                textKey.AddListener(BrowserKeyPressed);
            }
        }

    private void BrowserKeyPressed(TextMeshKey key)
    {
        if (key.GetText.Length > 1){
            for (int i = 0; i < key.GetText.Length; i++)
            {
                webBrowserController.ReceiveInput(key.GetText[i].ToString());
            }
        }else{
            webBrowserController.ReceiveInput(key.GetText);
        }
        
    }
    
    public void DeleteKey(){
        webBrowserController.ReceiveInput("Delete");
    }
    public void Backspace(){
        webBrowserController.ReceiveInput("Backspace");
    }

    public void ShowVirtualKeyboard(){
        showTweenBrowser.DOPlayForward();
    }

    public void HideVirtualKeyboard(){
        showTweenBrowser.DOPlayBackwards();
    }
}
