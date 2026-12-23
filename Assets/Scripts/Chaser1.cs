using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaser1 : MonoBehaviour
{
    public Transform player;
    public float speed = 4f;

    public GameObject jumpscareImage;

    [Header("Dialogue Settings")]
    public GameObject dialoguePanel;

    [Header("Footstep Sound")]
    public AudioSource footstepSource;
    public float footstepInterval = 1.2f;

    [Header("Jumpscare Sound")]
    public AudioSource jumpscareAudio;

    private float footstepTimer = 0f;

    private bool triggered = false;
    private Animator animator;
    private bool permanentlyStopped = false;

    void Start()
    {
        player = GameObject.Find("fr1").transform;

        animator = GetComponent<Animator>();

        jumpscareImage.SetActive(false);

        animator.Play("b1_walking");
    }

    void Update()
    {
        // 점프스케어 발생
        if (triggered)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                Time.timeScale = 1f;

                SceneManager.LoadScene("HospitalRoom 1");
            }

            return;
        }

        if (triggered || permanentlyStopped) return;

        // 몬스터 이동
        transform.position += Vector3.right * speed * Time.deltaTime;

        // 발소리 반복 재생
        footstepTimer += Time.deltaTime;

        if (footstepTimer >= footstepInterval)
        {
            footstepSource.PlayOneShot(footstepSource.clip);

            footstepTimer = 0f;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "fr1")
        {
            triggered = true;

            animator.speed = 0f;

            // 점프스케어 이미지 출력
            jumpscareImage.SetActive(true);

            // 점프스케어 효과음 재생
            jumpscareAudio.Play();

            Time.timeScale = 0f;
        }
    }

    public void StopPermanently()
    {
        permanentlyStopped = true;

        animator.speed = 0f;

        footstepTimer = 0f;
    }
}