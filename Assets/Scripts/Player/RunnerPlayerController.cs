using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class RunnerPlayerController : MonoBehaviour
{
    [Header("Forward Run")]
    public float forwardSpeed = 8f;          // 초당 전진 속도(Z+)
    public float laneOffset = 2f;            // 레인 간 X 간격(−2, 0, +2)
    public float laneChangeSpeed = 12f;      // 레인 보간 속도.

    [Header("Jump / Gravity")]
    public float jumpSpeed = 6.5f;           // 점프 초기 상승 속도.
    public float gravity = 20f;              // 중력 가속.

    [Header("Slide")]
    public float slideDuration = 0.6f;       // 슬라이드 유지 시간.
    public float slideHeight = 1.2f;         // 슬라이드 중 캡슐 높이.
    public float slideCenterY = 0.6f;        // 슬라이드 중 캡슐 센터 Y

    [Header("References")]
    public Animator anim;                    // 모델의 Animator
    public Transform modelRoot;              // 시각 모델(회전 보정, 선택)

    private CharacterController cc;
    private int laneIndex = 0;               // -1, 0, +1
    private float targetX = 0f;              // 목표 X
    private float vy = 0f;                   // 수직 속도.
    private bool isSliding = false;          // 슬라이드 중?
    private float slideTimer = 0f;           // 슬라이드 잔여.

    private float defaultHeight;
    private Vector3 defaultCenter;

    private void Awake()
    {
        cc = GetComponent<CharacterController>();

        if (cc == null)
        {
            Debug.LogError("CharacterController is missing on Player.");
        }

        if (anim == null)
        {
            Animator found = GetComponentInChildren<Animator>();

            if (found != null)
            {
                anim = found;
            }
        }

        defaultHeight = cc.height;
        defaultCenter = cc.center;
        targetX = 0f;
    }

    private void Update()
    {
        // --- 레인 전환 입력 ---
        if (Input.GetKeyDown(KeyCode.A) == true || Input.GetKeyDown(KeyCode.LeftArrow) == true)
        {
            laneIndex = laneIndex - 1;

            if (laneIndex < -1)
            {
                laneIndex = -1;
            }
        }

        if (Input.GetKeyDown(KeyCode.D) == true || Input.GetKeyDown(KeyCode.RightArrow) == true)
        {
            laneIndex = laneIndex + 1;

            if (laneIndex > 1)
            {
                laneIndex = 1;
            }
        }

        targetX = laneIndex * laneOffset;

        // --- 점프/중력 ---
        bool grounded = cc.isGrounded;

        if (grounded == true)
        {
            vy = -0.5f; // 접지 유지용 미세값
        }
        else
        {
            vy = vy - (gravity * Time.deltaTime);
        }

        if (Input.GetKeyDown(KeyCode.Space) == true && grounded == true && isSliding == false)
        {
            vy = jumpSpeed;
            TriggerJumpAnim();
        }

        // --- 슬라이드 ---
        if (Input.GetKeyDown(KeyCode.LeftControl) == true && grounded == true && isSliding == false)
        {
            StartSlide();
        }

        if (isSliding == true)
        {
            slideTimer = slideTimer - Time.deltaTime;

            if (slideTimer <= 0f)
            {
                EndSlide();
            }
        }

        // --- 실제 이동 계산 ---
        float curX = transform.position.x;
        float newX = Mathf.MoveTowards(curX, targetX, laneChangeSpeed * Time.deltaTime);

        float moveZ = forwardSpeed * Time.deltaTime;
        Vector3 delta = new Vector3(newX - curX, vy * Time.deltaTime, moveZ);

        cc.Move(delta);

        // --- 애니 파라미터 ---
        if (anim != null)
        {
            anim.SetFloat("Speed", forwardSpeed);
            anim.SetBool("IsGrounded", grounded);
            anim.SetBool("IsSliding", isSliding);
        }

        // --- 모델 방향 보정(선택) ---
        if (modelRoot != null)
        {
            modelRoot.localRotation = Quaternion.identity;
        }
    }

    private void StartSlide()
    {
        isSliding = true;
        slideTimer = slideDuration;

        cc.height = slideHeight;
        cc.center = new Vector3(cc.center.x, slideCenterY, cc.center.z);
    }

    private void EndSlide()
    {
        isSliding = false;

        cc.height = defaultHeight;
        cc.center = defaultCenter;
    }

    private void TriggerJumpAnim()
    {
        if (anim != null)
        {
            anim.SetTrigger("Jump");
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        // 장애물은 Tag = "Obstacle"
        if (hit.collider != null && hit.collider.CompareTag("Obstacle") == true)
        {
            RunnerGameManager gm = FindAnyObjectByType<RunnerGameManager>();

            if (gm != null)
            {
                gm.GameOver();
            }
        }
    }
}
