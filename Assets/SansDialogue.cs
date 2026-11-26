using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SansDialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("CG")]
    public GameObject cgObject;
    public Image cgImage;
    public GameObject black;

    [Header("Character")]
    public Image characterImage;

    [System.Serializable]
    public class DialogueLine
    {
        [TextArea(2, 5)]
        public string text;

        public Sprite cgSprite;

        public Sprite characterSprite;
    }

    [Header("Dialogue Sound")]
    public AudioSource audioSource;
    public AudioClip dialogueSE;

    [Header("Dialogue Lines")]
    public DialogueLine[] dialogueLines =
    {
        new DialogueLine
        {
            text = "1.",
            cgSprite = null,
            characterSprite = null
        },

        new DialogueLine
        {
            text = "2.",
            cgSprite = null,
            characterSprite = null
        },

        new DialogueLine
        {
            text = "3",
            cgSprite = null,
            characterSprite = null
        }
    };

    private bool playerNearby = false;
    private bool isTalking = false;
    private int currentLine = 0;

    void Update()
    {
        if (playerNearby && Input.GetKeyDown(KeyCode.Return))
        {
            if (!isTalking)
                StartDialogue();
            else
                NextDialogue();
        }
    }

    void StartDialogue()
    {
        if (dialogueLines.Length == 0)
            return;

        isTalking = true;
        currentLine = 0;

        dialoguePanel.SetActive(true);

        ApplyDialogueLine();

        SetPlayerMovement(false);
    }

    void NextDialogue()
    {
        currentLine++;

        if (currentLine >= dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        ApplyDialogueLine();
    }

    void ApplyDialogueLine()
    {
        DialogueLine line = dialogueLines[currentLine];

        // 대사 표시
        dialogueText.text = line.text;

        // 효과음 재생
        if (audioSource != null && dialogueSE != null)
        {
            audioSource.PlayOneShot(dialogueSE);
        }

        // CG 표시
        if (line.cgSprite != null)
        {
            cgImage.sprite = line.cgSprite;
            cgObject.SetActive(true);
            black.SetActive(true);
        }
        else
        {
            cgObject.SetActive(false);
            black.SetActive(false);
        }

        // 캐릭터 스프라이트 변경
        if (line.characterSprite != null)
        {
            characterImage.sprite = line.characterSprite;
            characterImage.enabled = true;
        }
        else
        {
            characterImage.enabled = false;
        }
    }

    void EndDialogue()
    {
        isTalking = false;

        dialoguePanel.SetActive(false);

        cgObject.SetActive(false);
        black.SetActive(false);

        characterImage.enabled = false;

        SetPlayerMovement(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            playerNearby = false;
    }

    void SetPlayerMovement(bool canMove)
    {
        GameObject player =
            GameObject.FindGameObjectWithTag("Player");

        if (player == null)
            return;

        MovingObject movement =
            player.GetComponent<MovingObject>();

        if (movement != null)
            movement.enabled = canMove;
    }
}

