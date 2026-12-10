
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.UI;

public class DialogueBox : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject panel;
    public TMP_Text nameText;
    public TMP_Text bodyText;

    [Header("Choice UI")]
    public GameObject choicePanel;
    public TMP_Text choiceText1;
    public TMP_Text choiceText2;

    [Header("Character Portrait")]
    public Image portraitImage;

    [Header("Book Image")]
    public GameObject bookImagePanel;
    public Image bookImage;

    [Header("Dialogue Settings")]
    public bool isOpen = false;
    public Talk nearTalk;
    public Door nearDoor;

    private Talk current;
    private int index = 0;
    private bool choosing = false;

    void Start()
    {
        panel.SetActive(false);
        choicePanel.SetActive(false);

        if (bookImagePanel != null)
            bookImagePanel.SetActive(false);

        if (portraitImage != null)
            portraitImage.gameObject.SetActive(false);
    }

    void Update()
    {
        Keyboard kb = Keyboard.current;

        if (kb == null) return;

        if (choosing)
        {
            if (kb.digit1Key.wasPressedThisFrame)
                Choose(1);
            else if (kb.digit2Key.wasPressedThisFrame)
                Choose(2);
        }
        else if (kb.eKey.wasPressedThisFrame)
        {
            if (isOpen)
            {
                Next();
            }
            else if (nearTalk != null)
            {
                // Talk의 Say()를 실행하여 효과음 재생
                nearTalk.Say();
            }
            else if (nearDoor != null)
            {
                nearDoor.Use();
            }
        }
    }

    public void Open(Talk talk)
    {
        current = talk;
        index = 0;
        isOpen = true;
        choosing = false;

        panel.SetActive(true);
        choicePanel.SetActive(false);

        // Book image
        bool showBook =
            current.showBookImage && current.bookImage != null;

        if (bookImage != null)
            bookImage.sprite = current.bookImage;

        if (bookImagePanel != null)
            bookImagePanel.SetActive(showBook);

        ShowLine();
    }

    void ShowLine()
    {
        DialogueLine line = current.lines[index];

        nameText.text = line.speaker;
        bodyText.text = line.text;

        // Character portrait
        if (portraitImage != null)
        {
            Sprite face = line.portrait;

            portraitImage.sprite = face;
            portraitImage.gameObject.SetActive(face != null);

            if (face != null &&
                line.portraitSize.x > 0 &&
                line.portraitSize.y > 0)
            {
                portraitImage.rectTransform.sizeDelta =
                    line.portraitSize;
            }
        }

        // Choices
        bool last = index == current.lines.Length - 1;

        if (last && !string.IsNullOrEmpty(current.choice1))
        {
            ShowChoices();
        }
        else
        {
            choicePanel.SetActive(false);
        }
    }

    void Next()
    {
        index++;

        if (index < current.lines.Length)
        {
            ShowLine();
        }
        else
        {
            Close();
        }
    }

    void ShowChoices()
    {
        choosing = true;

        choiceText1.text = "1. " + current.choice1;
        choiceText2.text = "2. " + current.choice2;

        choicePanel.SetActive(true);
    }

    void Choose(int number)
    {
        Talk chosen = current;

        Close();

        if (number == 1)
        {
            if (chosen.onChoice1 != null)
                chosen.onChoice1.Invoke();
        }
        else if (number == 2)
        {
            if (chosen.onChoice2 != null)
                chosen.onChoice2.Invoke();
        }
    }

    void Close()
    {
        choosing = false;
        isOpen = false;

        panel.SetActive(false);
        choicePanel.SetActive(false);

        if (portraitImage != null)
            portraitImage.gameObject.SetActive(false);

        if (bookImagePanel != null)
            bookImagePanel.SetActive(false);

        current = null;
    }
}