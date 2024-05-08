using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueSystem : MonoBehaviour
{
    [System.Serializable]
    public struct Speaker
    {
        public Image portraitImage;
        public Image dialogueImage;
        public TextMeshProUGUI speakerName;
        public TextMeshProUGUI dialogue;
        public GameObject arrow;
    }

    [System.Serializable]
    public struct DialogData
    {
        public int speakerIndex;
        public string name;
        public string dialogue;
    }

    [SerializeField] private Speaker[] speakers;

    [SerializeField] private DialogData[] dialogs;

    [SerializeField] private bool isAuto = true;
    private bool isFirst = true;

    private int currentDialogIndex = -1;    // 첫 번째 대사는 0번으로 출력된다. 따라서 시작 직전 넘버는 -1이 된다.
    private int currentSpeakerIndex = 0;    // 0번이면 캐릭터 이미지, 1번이면 실루엣 이미지

    public float textSpeed = 0.2f;
    public bool isTyping = false;

    public int IndexNumber = 0;

    public void Setup()
    {
        for (int i = 0; i < speakers.Length; i++)
        {
            // 오브젝트 채팅
            SetActiveObjects(speakers[i], false);
            speakers[i].portraitImage.gameObject.SetActive(false);
        }

        dialogs = WorldDialogueData.Instance.dialogueDatabase[IndexNumber].ToArray();
    }

    public bool UpdateDialog()
    {
        if (isFirst)
        {
            Setup();

            if (isAuto)
            {
                // 대사를 출력하는 함수 실행
                SetNextDialog();
            }

            isFirst = false;
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (isTyping)   // 타이핑이 진행 중인 상태
            {
                isTyping = false;

                StopAllCoroutines();
                SoundManager.Instance.StopSFX();
                speakers[currentSpeakerIndex].dialogue.text = dialogs[currentDialogIndex].dialogue;
                speakers[currentSpeakerIndex].arrow.SetActive(true);
            }

            // 대사가 남아있을 경우에는 다음 대사를 진행
            if(dialogs.Length > currentDialogIndex + 1)
            {
                SetNextDialog();
            }
            else
            {
                for (int i = 0; i < speakers.Length; i++)
                {
                    SetActiveObjects(speakers[i], false);
                    speakers[i].portraitImage.gameObject.SetActive(!isFirst);
                }

                return true;
            }
        }

        return false;
    }

    void SetNextDialog()
    {
        SetActiveObjects(speakers[currentSpeakerIndex], false);

        currentDialogIndex++;

        currentSpeakerIndex = dialogs[currentSpeakerIndex].speakerIndex;

        SetActiveObjects(speakers[currentSpeakerIndex], true);

        speakers[currentSpeakerIndex].speakerName.text = dialogs[currentDialogIndex].name;

        // speakers[currentSpeakerIndex].dialogue.text = dialogs[currentDialogIndex].dialogue;

        StartCoroutine(TypeSentence());
    }

    private void SetActiveObjects(Speaker speaker, bool visible)
    {
        speaker.dialogueImage.gameObject.SetActive(visible);
        speaker.speakerName.gameObject.SetActive(visible);
        speaker.dialogue.gameObject.SetActive(visible);
        speaker.portraitImage.gameObject.SetActive(visible);

        speaker.arrow.SetActive(false);
    }

    IEnumerator TypeSentence()
    {
        int index = 0;
        isTyping = true;

        while(index <= dialogs[currentDialogIndex].dialogue.Length)
        {
            // String에 첫 문자 부터 마지막 문자까지 반복
            speakers[currentSpeakerIndex].dialogue.text = dialogs[currentDialogIndex].dialogue.Substring(0, index);

            index++;
            SoundManager.Instance.PlaySFX(SoundManager.Instance.typeText);
            yield return new WaitForSeconds(textSpeed);
            SoundManager.Instance.StopSFX();
        }

        isTyping = false;

        speakers[currentSpeakerIndex].arrow.SetActive(true);
    }
}
