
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

    public void Say()
    {
        // 책 효과음 재생
        if (bookAudioSource != null)
        {
            bookAudioSource.Play();
        }

        // 대화창 열기
        dialogueBox.Open(this);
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