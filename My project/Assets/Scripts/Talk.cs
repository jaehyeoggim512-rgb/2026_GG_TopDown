using UnityEngine;
using UnityEngine.Events;

public class Talk : MonoBehaviour
{
    public DialogueLine[] lines;

    public string choice1;
    public string choice2;

    public UnityEvent onChoice1;
    public UnityEvent onChoice2;

    public GameObject prompt;

    public DialogueBox dialogueBox;

    // 책 이미지 설정
    public Sprite bookImage;
    public bool showBookImage = false;

    // 책 효과음 설정
    public AudioSource bookAudioSource;

    // 이 오브젝트에 말 걸 때 카메라가 이동할 위치 (Talk2만 넣어주면 됨!)
    public Transform cameraTarget;

    // 이 대화가 끝난 뒤 사라지게 할 오브젝트들 (여러 명 가능!)
    public GameObject[] hideOnEnd;

    private Vector3 savedCamPos;
    private bool movedCamera = false;
    private bool wasDialogueOpen = false;

    public void Say()
    {
        // 책 효과음 재생
        if (bookAudioSource != null)
        {
            bookAudioSource.Play();
        }

        // cameraTarget이 연결된 오브젝트일 때만 카메라 이동
        if (cameraTarget != null && Camera.main != null)
        {
            savedCamPos = Camera.main.transform.position;
            Camera.main.transform.position = new Vector3(
                cameraTarget.position.x,
                cameraTarget.position.y,
                savedCamPos.z
            );
            movedCamera = true;
        }

        // 대화창 열기
        dialogueBox.Open(this);
    }

    void Update()
    {
        if (dialogueBox == null) return;

        // 대화창이 방금 열렸는지 기록
        if (dialogueBox.isOpen)
        {
            wasDialogueOpen = true;
        }
        // 이전에 대화창이 열려 있다가 지금 닫힌 순간!
        else if (wasDialogueOpen)
        {
            wasDialogueOpen = false;

            // 1) 목록에 들어있는 오브젝트들을 전부 끄기
            if (hideOnEnd != null)
            {
                for (int i = 0; i < hideOnEnd.Length; i++)
                {
                    if (hideOnEnd[i] != null)
                    {
                        hideOnEnd[i].SetActive(false);
                    }
                }
            }

            // 2) 카메라를 옮겼던 상태면 원래 자리로 복귀
            if (movedCamera && Camera.main != null)
            {
                Camera.main.transform.position = savedCamPos;
                movedCamera = false;
            }
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(true);
            dialogueBox.nearTalk = this;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            prompt.SetActive(false);

            if (dialogueBox.nearTalk == this)
            {
                dialogueBox.nearTalk = null;
            }
        }
    }
}