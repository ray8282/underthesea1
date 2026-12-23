using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class SansDialogue : MonoBehaviour
{
    [Header("Password Settings")]
    public bool usePassword = false;

    [Header("Scene Start Event")]
    public bool startOnSceneLoad = false;

    public Chaser chaser;
    public Chaser1 chaser1;

    [Header("Password Sound")]
    public AudioSource passwordAudioSource;
    public AudioClip numberKeySE;
    public AudioClip completeSE;

    [Header("Complete Effect")]
    public float blinkInterval = 0.12f;

    private Coroutine blinkRoutine;

    [Header("Next Scene")]
    public string nextSceneName;

    [Header("Password UI")]
    public GameObject passwordUI;
    public TMP_Text[] passwordDigitTexts = new TMP_Text[4];
    public TMP_Text cursorText;
    public TMP_Text completeText;

    public string correctPassword = "1234";

    [Header("After Password Dialogue")]
    public DialogueLine[] afterPasswordLines;

    private string enteredPassword = "";
    private bool passwordActive = false;
    private bool passwordSolved = false;
    private bool eventStarted = false;
    private bool playingAfterPassword = false;

    [Header("Dialogue UI")]
    public GameObject dialoguePanel;
    public TMP_Text dialogueText;

    [Header("CG")]
    public GameObject cgObject;
    public Image cgImage;
    public GameObject black;

    [Header("Character")]
    public Image characterImage;

    [Header("Nameplate")]
    public Image nameplateImage;

    [System.Serializable]
    public class DialogueLine
    {
        [TextArea(2, 5)]
        public string text;

        public Sprite cgSprite;
        public Sprite characterSprite;
        public Sprite nameplateSprite;
        public AudioClip soundEffect;
        public bool showDialogueBox = true;
    }

    [Header("Dialogue Lines")]
    public DialogueLine[] dialogueLines =
    {
        new DialogueLine
        {
            text = "1",
            cgSprite = null,
            characterSprite = null,
            soundEffect = null
        },

        new DialogueLine
        {
            text = "2",
            cgSprite = null,
            characterSprite = null,
            soundEffect = null
        },

        new DialogueLine
        {
            text = "3",
            cgSprite = null,
            characterSprite = null,
            soundEffect = null
        }
    };

    [Header("Dialogue Sound")]
    public AudioSource audioSource;

    [Header("Character Fade")]
    public float characterFadeDuration = 0.005f;

    private bool playerNearby = false;
    private bool isTalking = false;
    private int currentLine = 0;

    private Coroutine characterFadeRoutine;

    void Start()
    {
        if (passwordUI != null)
            passwordUI.SetActive(false);

        if (completeText != null)
            completeText.gameObject.SetActive(false);

        // 씬 진입 시 자동 대화 시작
        if (startOnSceneLoad)
        {
            StartDialogue();
        }
    }

    void Update()
    {
       // 비밀번호 입력 중
       if (passwordActive)
       {
           // B키로 입력 취소
           if (!passwordSolved && Input.GetKeyDown(KeyCode.B))
           {
               CancelPassword();
               return;
           }

           if (!passwordSolved)
           {
               HandlePasswordInput();
           }

           return;
       }

        // 일반 대화 진행
        if (Input.GetKeyDown(KeyCode.Return) ||
            Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            if (isTalking)
            {
                NextDialogue();
            }
            else if (playerNearby && !eventStarted)
            {
                StartDialogue();
            }
        }
    }

    void StartDialogue()
    {
        if (passwordUI != null)
        {
            passwordUI.SetActive(false);
        }

        if (dialogueLines.Length == 0)
            return;

        isTalking = true;

        // Chaser 몬스터 정지
        if (chaser != null)
        {
            chaser.StopPermanently();
        }

        // Chaser1 몬스터 정지
        if (chaser1 != null)
        {
            chaser1.StopPermanently();
        }

        eventStarted = true;
        playingAfterPassword = false;
        currentLine = 0;

        dialoguePanel.SetActive(true);

        ApplyDialogueLine();

        SetPlayerMovement(false);
    }

    void NextDialogue()
    {
        DialogueLine[] activeLines =
            playingAfterPassword ? afterPasswordLines : dialogueLines;

        currentLine++;

        if (currentLine >= activeLines.Length)
        {
            if (!playingAfterPassword)
            {
                if (usePassword)
            {
                    ShowPassword();
            }
            else
            {
                    EndDialogue();
            }
        }
        else
        {
            EndDialogue();
        }

            return;
        }

        ApplyDialogueLine();
    }

  void ApplyDialogueLine()
{
    DialogueLine[] activeLines =
    playingAfterPassword ? afterPasswordLines : dialogueLines;

    DialogueLine line = activeLines[currentLine];

    // 대사 표시
    dialogueText.text = line.text;

    // 대사창 표시 여부
    dialoguePanel.SetActive(line.showDialogueBox);

    // 개별 효과음
    if (audioSource != null && line.soundEffect != null)
    {
        audioSource.PlayOneShot(line.soundEffect);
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

    // 이름표 이미지 변경
    if (nameplateImage != null)
    {
        if (line.showDialogueBox && line.nameplateSprite != null)
        {
            nameplateImage.sprite = line.nameplateSprite;
            nameplateImage.enabled = true;
        }
        else
        {
            nameplateImage.enabled = false;
        }
    }

    // 캐릭터 스프라이트 변경
    if (characterFadeRoutine != null)
    {
        StopCoroutine(characterFadeRoutine);
        characterFadeRoutine = null;
    }

    // 첫 번째 대사는 즉시 표시
    if (currentLine == 0)
    {
        if (line.characterSprite != null)
        {
            characterImage.sprite = line.characterSprite;

            Color color = characterImage.color;
            color.a = 1f;
            characterImage.color = color;

            characterImage.enabled = true;
        }
        else
        {
            characterImage.enabled = false;
        }
    }
    else
    {
        // 두 번째 대사부터 페이드 적용
        characterFadeRoutine = StartCoroutine(
            ChangeCharacterSprite(line.characterSprite)
        );
    }
}

 
void EndDialogue()
{
    // 패스워드 이후 대화인지 확인
    bool shouldLoadNextScene = playingAfterPassword;

    isTalking = false;

    dialoguePanel.SetActive(false);
    cgObject.SetActive(false);
    black.SetActive(false);
    characterImage.enabled = false;

    eventStarted = false;
    playingAfterPassword = false;

    SetPlayerMovement(true);

    // 패스워드 이후 대화이거나,
    // 일반 대화에서 다음 씬 이름을 설정했다면 이동
    if ((shouldLoadNextScene || !usePassword) &&
        !string.IsNullOrEmpty(nextSceneName))
    {
        SceneFade.LoadSceneWithFade(nextSceneName);
    }
}

    IEnumerator ChangeCharacterSprite(Sprite newSprite)
    {
        if (characterImage == null)
            yield break;

        // 기존 캐릭터 페이드 아웃
        if (characterImage.enabled)
        {
            yield return StartCoroutine(FadeCharacterAlpha(0f));
        }

        // 새 스프라이트가 없으면 숨기기
        if (newSprite == null)
        {
            characterImage.enabled = false;
            characterFadeRoutine = null;
            yield break;
        }

        // 새 스프라이트 적용
        characterImage.sprite = newSprite;

        Color color = characterImage.color;
        color.a = 0f;
        characterImage.color = color;

        characterImage.enabled = true;

        // 새 캐릭터 페이드 인
        yield return StartCoroutine(FadeCharacterAlpha(1f));

        characterFadeRoutine = null;
    }

    IEnumerator FadeCharacterAlpha(float targetAlpha)
    {
        float startAlpha = characterImage.color.a;
        float elapsed = 0f;

        if (characterFadeDuration <= 0f)
        {
            Color instantColor = characterImage.color;
            instantColor.a = targetAlpha;
            characterImage.color = instantColor;
            yield break;
        }

        while (elapsed < characterFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            Color color = characterImage.color;

            color.a = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(elapsed / characterFadeDuration)
            );

            characterImage.color = color;

            yield return null;
        }

        Color finalColor = characterImage.color;
        finalColor.a = targetAlpha;
        characterImage.color = finalColor;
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
    void ShowPassword()
    {
        isTalking = false;

        dialoguePanel.SetActive(false);
        cgObject.SetActive(false);
        black.SetActive(false);
        characterImage.enabled = false;

        passwordActive = true;
        passwordSolved = false;
        enteredPassword = "";

        passwordUI.SetActive(true);
        completeText.gameObject.SetActive(false);

        UpdatePasswordDisplay();

        // 비밀번호 입력 중에는 플레이어 이동 금지
        SetPlayerMovement(false);
    }

    void CancelPassword()
    {
        passwordActive = false;
        passwordSolved = false;

        enteredPassword = "";

        // 비밀번호 창 닫기
        passwordUI.SetActive(false);

        // Complete 숨기기
        if (completeText != null)
        {
            completeText.gameObject.SetActive(false);
            completeText.enabled = true;
        }

        // 커서 초기화
        if (cursorText != null)
            cursorText.gameObject.SetActive(true);

        // 숫자 초기화
        UpdatePasswordDisplay();

        // 이벤트 초기화
        isTalking = false;
        eventStarted = false;
        playingAfterPassword = false;

        // 플레이어 이동 가능
        SetPlayerMovement(true);
    }

    IEnumerator AutoStartAfterPasswordDialogue()
    {
        yield return new WaitForSecondsRealtime(1.5f);

        if (passwordActive && passwordSolved)
        {
            StartAfterPasswordDialogue();
        }
    }
    
    void StartAfterPasswordDialogue()
    {
        // Complete 깜빡임 정지
        passwordSolved = false;

        if (blinkRoutine != null)
        {
            StopCoroutine(blinkRoutine);
            blinkRoutine = null;
        }

        completeText.enabled = true;

        passwordUI.SetActive(false);
        passwordActive = false;

        playingAfterPassword = true;
        currentLine = 0;

        if (afterPasswordLines == null ||
            afterPasswordLines.Length == 0)
        {
            SetPlayerMovement(true);
            return;
        }

        isTalking = true;

        dialoguePanel.SetActive(true);

        ApplyDialogueLine();

        SetPlayerMovement(false);
    }


    void HandlePasswordInput()
    {
        int digit = GetPressedDigit();

        if (digit >= 0 && enteredPassword.Length < 4)
        {
            enteredPassword += digit.ToString();

            if (passwordAudioSource != null && numberKeySE != null)
            {
                passwordAudioSource.PlayOneShot(numberKeySE);
            }

            UpdatePasswordDisplay();

            if (enteredPassword.Length == 4)
            {
                CheckPassword();
            }
        }

        // Backspace로 마지막 숫자 지우기
        if (Input.GetKeyDown(KeyCode.Backspace) &&
            enteredPassword.Length > 0)
        {
            enteredPassword =
                enteredPassword.Substring(0, enteredPassword.Length - 1);

            UpdatePasswordDisplay();
        }
    }

    int GetPressedDigit()
    {
        if (Input.GetKeyDown(KeyCode.Alpha0) ||
            Input.GetKeyDown(KeyCode.Keypad0)) return 0;

        if (Input.GetKeyDown(KeyCode.Alpha1) ||
            Input.GetKeyDown(KeyCode.Keypad1)) return 1;

        if (Input.GetKeyDown(KeyCode.Alpha2) ||
            Input.GetKeyDown(KeyCode.Keypad2)) return 2;

        if (Input.GetKeyDown(KeyCode.Alpha3) ||
            Input.GetKeyDown(KeyCode.Keypad3)) return 3;

        if (Input.GetKeyDown(KeyCode.Alpha4) ||
            Input.GetKeyDown(KeyCode.Keypad4)) return 4;

        if (Input.GetKeyDown(KeyCode.Alpha5) ||
            Input.GetKeyDown(KeyCode.Keypad5)) return 5;

        if (Input.GetKeyDown(KeyCode.Alpha6) ||
            Input.GetKeyDown(KeyCode.Keypad6)) return 6;

        if (Input.GetKeyDown(KeyCode.Alpha7) ||
            Input.GetKeyDown(KeyCode.Keypad7)) return 7;

        if (Input.GetKeyDown(KeyCode.Alpha8) ||
            Input.GetKeyDown(KeyCode.Keypad8)) return 8;

        if (Input.GetKeyDown(KeyCode.Alpha9) ||
            Input.GetKeyDown(KeyCode.Keypad9)) return 9;

        return -1;
    }

    void UpdatePasswordDisplay()
    {
        for (int i = 0; i < 4; i++)
        {
            passwordDigitTexts[i].text =
                i < enteredPassword.Length
                ? enteredPassword[i].ToString()
                : "";
        }

       // 커서를 다음 입력 위치로 이동
        if (cursorText != null)
        {
            if (enteredPassword.Length < 4)
            {
                cursorText.gameObject.SetActive(true);

                cursorText.rectTransform.anchoredPosition =
                    passwordDigitTexts[enteredPassword.Length]
                    .rectTransform.anchoredPosition;
            }
            else
            {
                cursorText.gameObject.SetActive(false);
            }
        }
    }

    void CheckPassword()
    {
        if (enteredPassword == correctPassword)
        {
            passwordSolved = true;

            // 숫자 전부 숨기기
            foreach (TMP_Text digitText in passwordDigitTexts)
            {
                if (digitText != null)
                    digitText.text = "";
            }

            // 커서 숨기기
            if (cursorText != null)
                cursorText.gameObject.SetActive(false);

            // Complete 표시
            completeText.gameObject.SetActive(true);
            completeText.enabled = true;

            // 성공 효과음
            if (passwordAudioSource != null && completeSE != null)
            {
                passwordAudioSource.PlayOneShot(completeSE);
            }

            // 반짝이는 효과 시작
            if (blinkRoutine != null)
                StopCoroutine(blinkRoutine);

            blinkRoutine = StartCoroutine(BlinkComplete());
            StartCoroutine(AutoStartAfterPasswordDialogue());
        }
        else
        {
            // 틀렸으면 초기화
            enteredPassword = "";
            UpdatePasswordDisplay();
        }
    }

    IEnumerator BlinkComplete()
    {
        // 총 2번 깜빡이기
        for (int i = 0; i < 2; i++)
        {
            completeText.enabled = true;
            yield return new WaitForSecondsRealtime(blinkInterval);

            completeText.enabled = false;
            yield return new WaitForSecondsRealtime(blinkInterval);
        }

        // 깜빡임 종료 후 계속 표시
        completeText.enabled = true;

        blinkRoutine = null;
    }
}

