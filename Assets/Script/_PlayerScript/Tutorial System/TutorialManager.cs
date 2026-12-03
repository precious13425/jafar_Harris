using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    public List<tut_data> tut_Datas;
    public TutorialSO tutorialSO;
    [Header("Bisuals")]
    public GameObject uiVisuals;
    public TMP_Text messageText,prompt_text;
    public Button acceptButton;

    public int curid=-1;

    public UnityEvent OnENdCall;
 
    private void Start() {

        //subscribe to event
        TutorialSO.OntutCall+=Show;

        //populate accept button
        if(acceptButton)
        {
            acceptButton.onClick.RemoveAllListeners();
            acceptButton.onClick.AddListener(Callnext);
        }
        //populate the data list
        if (tutorialSO)
        {
            if (tutorialSO.allDialogues.Count > 0)
            {
                foreach (var item in tutorialSO.allDialogues)
                {
                    tut_Datas.Add(new tut_data(item));
                }
            }
        }
    }

    private void Callnext()
    {
        uiVisuals.SetActive(false);
        OnENdCall?.Invoke();
    }

    public void Show(int id)
    {
        if (id >= tut_Datas.Count)
        return;

        //populate visuals
        var dm=tut_Datas[id];
        messageText.text=dm.call1;
        prompt_text.text=dm.call2;

        uiVisuals.SetActive(true);
    }

    void OnDestroy()
    {
        TutorialSO.OntutCall-=Show;

    }
}
