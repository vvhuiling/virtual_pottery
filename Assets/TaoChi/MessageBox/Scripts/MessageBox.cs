using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class MessageBox : MonoBehaviour
{
    [SerializeField]
    private Text contentText = null;
    [SerializeField]
    private Text titleText = null;
    [SerializeField]
    private InputField inputField = null;
    [SerializeField]
    private Button okButton = null;
    [SerializeField]
    private Button cancelButton = null;

    private static MessageBox m_instance = null;
    public static MessageBox Instance
    {
        get
        {
            if (m_instance == null)
                m_instance = FindObjectOfType<MessageBox>();
            return m_instance;
        }
    }

    private void Awake()
    {
        if (m_instance == null)
            m_instance = this;
        else
        {
            if (m_instance != this)
            {
                Destroy(gameObject);
                return;
            }
        }

        okButton.onClick.AddListener(delegate { Close(true); });
        cancelButton.onClick.AddListener(delegate { Close(false); });
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    private void Close(bool isOk)
    {
        if (inputCallback != null)
            inputCallback.Invoke(inputField.text);
        else
            callbackOnClose?.Invoke(isOk);

        --ShowCount;
        if( ShowCount <= 0 )
            gameObject.SetActive(false);
    }

    public static void Alert( string content, string title )
    {
        Show(content, title, null, null, false, null );
    }

    public static void Prompt( string content, string title, UnityAction<string> inputText, string defText = null )
    {
        Show(content, title, inputText, null, true, defText );
    }

    public static void Confirm( string content, string title, UnityAction<bool> onClose )
    {
        Show(content, title, null, onClose, true, null );
    }

    private static int ShowCount = 0;
    private static UnityAction<bool> callbackOnClose = null;
    private static UnityAction<string> inputCallback = null;
    private static void Show( string content, string title, UnityAction<string> input, UnityAction<bool> close, bool yesno, string defText = null )
    {
        if (ShowCount == 0)
            Instance.gameObject.SetActive(true);

        ++ShowCount;

        Instance.contentText.text = content;
        Instance.titleText.text = title;

        if (input != null)
        {
            Instance.inputField.gameObject.SetActive(true);
            if (string.IsNullOrWhiteSpace(defText))
                Instance.inputField.text = "";
            else
                Instance.inputField.text = defText;
        }
        else
            Instance.inputField.gameObject.SetActive(false);
        
        inputCallback = input;
        callbackOnClose = close;
        Instance.cancelButton.gameObject.SetActive(yesno);
    }
}
