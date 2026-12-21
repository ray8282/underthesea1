using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaser1 : MonoBehaviour
{
    public Transform player;
    public float speed = 4f;

    public GameObject jumpscareImage;

    [Header("Dialogue Settings")]
    public GameObject dialoguePanel;

    private bool triggered = false;
    private Animator animator;

    void Start()
    {
        player = GameObject.Find("fr1").transform;

        animator = GetComponent<Animator>();

        jumpscareImage.SetActive(false);

        animator.Play("b1_walking");
    }

    void Update()
    {
        // 점프스케어가 발생한 경우
        if (triggered)
        {
            // Enter 키를 누르면 씬 재시작
            if (Input.GetKeyDown(KeyCode.Return))
            {
                Time.timeScale = 1f;

                SceneManager.LoadScene("Hallway_bunny");
            }

            return;
        }

        // 대화창이 열려 있으면 추격 정지
        if (dialoguePanel != null && dialoguePanel.activeInHierarchy)
        {
            animator.speed = 0f;
            return;
        }

        // 대화가 끝나면 애니메이션 재개
        animator.speed = 1f;

        // 오른쪽 이동
        transform.position += Vector3.right * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "fr1")
        {
            triggered = true;

            animator.speed = 0f;

            jumpscareImage.SetActive(true);

            Time.timeScale = 0f;
        }
    }
}