using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBall : MonoBehaviour
{
    private Rigidbody rigid;
    private bool isNotJumping = true;

    [Header("--- 이동 및 점프 설정 ---")]
    [SerializeField] private int jumpPower = 30;
    [SerializeField] private int speed = 50;
    [SerializeField] private int maxspeed = 100;

    [Header("Player State")]
    public bool isSpecialState = false;

    [Header("Target Components")]
    public Renderer targetRenderer;

    [Header("Transparency Settings (자체 투명도)")]
    [Range(0f, 1f)] public float normalAlpha = 1.0f;
    [Range(0f, 1f)] public float specialAlpha = 0.3f;
    public float fadeSpeed = 5f;

    [Header("Self-Brightness Settings (자체 발광/Emission)")]
    [ColorUsage(true, true)] public Color normalEmission = Color.black;
    [ColorUsage(true, true)] public Color specialEmission = Color.white * 3f;

    private Material targetMaterial;
    private Color baseColor;
    private float currentAlpha;
    private Color currentEmission;

    private Vector3 moveInput;
    private bool isTimerRunning;
    private bool jumpBoost = false;
    private bool isDead;
    private float lastGroundedY;

    // 스테이지 내 휘발성 상태 (저장 데이터와 무관, 스테이지 재시작 시 초기화됨)
    private readonly HashSet<string> heldKeys = new HashSet<string>();

    // 모듈 이음새처럼 바닥 두 개를 동시에 밟는 순간에도 착지 상태를 잃지 않도록 접촉 중인 바닥을 모두 추적함.
    private readonly GroundContactTracker groundContacts = new GroundContactTracker();

    void Awake()
    {
        rigid = GetComponent<Rigidbody>();
        lastGroundedY = rigid.position.y;
    }

    void Start()
    {
        if (targetRenderer == null)
        {
            targetRenderer = GetComponent<Renderer>();
        }

        if (targetRenderer != null)
        {
            targetMaterial = targetRenderer.material;
            baseColor = targetMaterial.color;
            currentAlpha = baseColor.a;

            targetMaterial.EnableKeyword("_EMISSION");
            if (targetMaterial.HasProperty("_EmissionColor"))
            {
                currentEmission = targetMaterial.GetColor("_EmissionColor");
            }
        }

        ApplySelectedSkin();
    }

    private void ApplySelectedSkin()
    {
        if (PlayerDataManager.Instance == null) return;

        string selectedId = PlayerDataManager.Instance.Data.selectedSkinId;
        if (string.IsNullOrEmpty(selectedId)) return;

        SkinData[] allSkins = Resources.LoadAll<SkinData>("Skins");
        SkinData selected = System.Array.Find(allSkins, s => s.skinId == selectedId);
        if (selected != null) ApplySkin(selected);
    }

    public void ApplySkin(SkinData skin)
    {
        if (skin == null) return;
        baseColor = skin.baseColor;
    }

    void Update()
    {
        if (targetMaterial != null)
        {
            float targetAlpha = isSpecialState ? specialAlpha : normalAlpha;
            Color targetEmission = jumpBoost ? (Color.white * 2.0f) : (isSpecialState ? specialEmission : normalEmission);

            currentAlpha = Mathf.Lerp(currentAlpha, targetAlpha, Time.deltaTime * fadeSpeed);
            Color newColor = baseColor;
            newColor.a = currentAlpha;
            targetMaterial.color = newColor;

            if (targetMaterial.HasProperty("_EmissionColor"))
            {
                currentEmission = Color.Lerp(currentEmission, targetEmission, Time.deltaTime * fadeSpeed);
                targetMaterial.SetColor("_EmissionColor", currentEmission);
            }
        }

        // 상승/하강 모듈은 절대 높이가 스테이지마다 달라지므로, 마지막으로 밟은 바닥 기준 상대 낙하 거리로 판정함.
        if (PlayerFallRules.IsFatal(rigid.position.y, lastGroundedY))
        {
            PlayerDead();
        }
    }

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector3>();
    }

    // 모바일 가상 조이스틱(MobileJoystick)이 키보드 입력을 거치지 않고 바로 호출하는 공개 진입점.
    public void SetMoveInput(Vector3 input)
    {
        moveInput = input;
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed) TryPerformJump();
    }

    // 모바일 점프 버튼(MobileJumpButton)이 Input System 콜백을 거치지 않고 바로 호출하는 공개 진입점.
    public void RequestJump()
    {
        TryPerformJump();
    }

    private void TryPerformJump()
    {
        if (!isNotJumping || GameManager.Instance == null || isDead || GameManager.Instance.IsStageInputBlocked) return;

        if (!GameManager.Instance.IsTimerRunning)
        {
            GameManager.Instance.StartTimer();
        }

        if (GameManager.Instance.TryJump())
        {
            isNotJumping = false;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayJumpSound();

            if (jumpBoost)
            {
                jumpBoost = false;
                if (AudioManager.Instance != null) AudioManager.Instance.PlaySuperjumpSound();
                rigid.AddForce(new Vector3(0, jumpPower * 2f, 0), ForceMode.Impulse);
            }
            else rigid.AddForce(new Vector3(0, jumpPower, 0), ForceMode.Impulse);

            if (HUDController.Instance != null) HUDController.Instance.UIReset();
        }
        else
        {
            PlayerDead();
        }
    }

    private void OnReset(InputValue value)
    {
        if (value.isPressed)
        {
            PlayerDead();
        }
    }

    void FixedUpdate()
    {
        float h = moveInput.x;
        float v = moveInput.z;
        if (isDead || GameManager.Instance == null || GameManager.Instance.IsStageInputBlocked) return;

        isTimerRunning = GameManager.Instance.IsTimerRunning;
        if ((h != 0 || v != 0) && !isTimerRunning)
        {
            GameManager.Instance.StartTimer();
        }

        // 뒤로 갈 수 없다는 게임의 핵심 규칙. 난이도와 관계없이 항상 적용됩니다.
        if (v < 0)
        {
            v = 0;
        }
        rigid.AddForce(new Vector3(h, 0, v) * speed, ForceMode.Force);
        rigid.linearVelocity = PlayerMoveRules.ClampHorizontal(rigid.linearVelocity, maxspeed);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            groundContacts.Enter(collision.collider);
            isNotJumping = true;
            lastGroundedY = rigid.position.y;
        }
        else if (collision.gameObject.CompareTag("Pad"))
        {
            groundContacts.Enter(collision.collider);
            isNotJumping = true;
            jumpBoost = true;
            lastGroundedY = rigid.position.y;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor") || collision.gameObject.CompareTag("Pad"))
        {
            groundContacts.Exit(collision.collider);
            if (!groundContacts.IsGrounded) isNotJumping = false;
            lastGroundedY = rigid.position.y;
        }
    }

    private void PlayerDead()
    {
        if (isDead) return;
        isDead = true;

        if (AudioManager.Instance != null) AudioManager.Instance.PlayDeadSound();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerDead();
        }
    }

    // LockedDoor 등 외부 상호작용 컴포넌트가 사망을 유발할 수 있도록 하는 공개 진입점.
    public void Die()
    {
        PlayerDead();
    }

    public void AddKey(string keyId)
    {
        heldKeys.Add(keyId);
    }

    public bool HasKey(string keyId)
    {
        return heldKeys.Contains(keyId);
    }

    public void ConsumeKey(string keyId)
    {
        heldKeys.Remove(keyId);
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance == null || GameManager.Instance.IsStageInputBlocked) return;

        if (other.gameObject.CompareTag("Item"))
        {
            GameManager.Instance.GetItem();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayItemSound();
            other.gameObject.SetActive(false);

            if (HUDController.Instance != null) HUDController.Instance.UIReset();
        }
        else if (other.gameObject.CompareTag("GameController"))
        {
            PlayerDead();
        }
        else if (other.gameObject.CompareTag("Finish"))
        {
            if (GameManager.Instance.IsStageClearable())
            {
                if (AudioManager.Instance != null) AudioManager.Instance.PlayNextStageSound();
                GameManager.Instance.LoadNextStage();
            }
            else
            {
                PlayerDead();
            }
        }
        else if (other.gameObject.CompareTag("Fire"))
        {
            PlayerDead();
        }
        else if (other.gameObject.CompareTag("Door"))
        {
            LockedDoor door = other.gameObject.GetComponent<LockedDoor>();
            if (door != null) door.TryOpen(this);
        }
    }
}

public static class PlayerMoveRules
{
    // 수직 속도(점프·낙하)는 그대로 두고 수평 속도만 maxSpeed로 제한함.
    public static Vector3 ClampHorizontal(Vector3 velocity, float maxSpeed)
    {
        Vector2 horizontal = new Vector2(velocity.x, velocity.z);
        if (maxSpeed <= 0f || horizontal.sqrMagnitude <= maxSpeed * maxSpeed) return velocity;

        horizontal = horizontal.normalized * maxSpeed;
        return new Vector3(horizontal.x, velocity.y, horizontal.y);
    }
}

public sealed class GroundContactTracker
{
    private readonly HashSet<Collider> contacts = new HashSet<Collider>();

    public bool IsGrounded
    {
        get
        {
            // 비활성화·파괴된 바닥은 Exit 콜백 없이 사라질 수 있으므로 조회 시 정리함.
            contacts.RemoveWhere(c => c == null || !c.enabled || !c.gameObject.activeInHierarchy);
            return contacts.Count > 0;
        }
    }

    public void Enter(Collider collider)
    {
        if (collider != null) contacts.Add(collider);
    }

    public void Exit(Collider collider)
    {
        contacts.Remove(collider);
    }
}

public static class PlayerFallRules
{
    public const float FatalDistance = 10f;

    public static bool IsFatal(float currentY, float lastGroundedY)
    {
        return currentY < lastGroundedY - FatalDistance;
    }
}
