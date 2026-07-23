using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerBall : MonoBehaviour
{
    private Rigidbody rigid;
    private bool isNotJumping = true;

    [Header("--- 이동 및 점프 설정 ---")]
    [SerializeField] private int jumpPower = 30;
    [SerializeField] private int speed = 50;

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

    void Awake()
    {
        rigid = GetComponent<Rigidbody>();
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
    }

    void Update()
    {
        if (targetMaterial == null) return;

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

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector3>();
    }

    private void OnJump(InputValue value)
    {
        if (value.isPressed && isNotJumping && GameManager.Instance != null)
        {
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
        isTimerRunning = GameManager.Instance.IsTimerRunning;
        if ((h != 0 || v != 0) && !isTimerRunning)
        {
            GameManager.Instance.StartTimer();
        }

        if (v < 0 && GameManager.Instance != null && GameManager.Instance.currentDifficulty != GameManager.Difficulty.Easy && GameManager.Instance.currentDifficulty != GameManager.Difficulty.Practice)
        {
            v = 0;
        }
        rigid.AddForce(new Vector3(h, 0, v) * speed, ForceMode.Force);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Floor"))
        {
            isNotJumping = true;
        }
        else if (collision.gameObject.CompareTag("Pad"))
        {
            isNotJumping = true;
            jumpBoost = true;
        }
    }

    private void PlayerDead()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayDeadSound();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnPlayerDead();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance == null) return;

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
    }
}