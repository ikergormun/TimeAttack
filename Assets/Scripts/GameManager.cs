using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] PlayerController player;
    [SerializeField] TMP_Text timerText;
    [SerializeField] TMP_Text messageText;
    [SerializeField] float startTime = 30f;

    float timeLeft;
    Vector2 respawnPoint;
    InputAction restartAction;
    public bool IsPlaying { get; private set; }

    void Awake()
    {
        Instance = this;
        restartAction = InputSystem.actions.FindAction("Player/Restart");
        Time.timeScale = 1f;
    }

    void Start()
    {
        timeLeft = startTime;
        respawnPoint = player.transform.position;
        messageText.text = "";
        IsPlaying = true;
    }

    void Update()
    {
        if (restartAction.WasPressedThisFrame())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        if (!IsPlaying) return;

        timeLeft = Mathf.Max(0f, timeLeft - Time.deltaTime);
        timerText.text = $"Tiempo: {timeLeft:0.0}";
        if (timeLeft <= 0f) End("¡Se acabó el tiempo!\nPulsa R para reiniciar");
    }

    public void ReachCheckpoint(Vector2 position, float bonus)
    {
        respawnPoint = position;
        timeLeft += bonus;
    }

    public void KillPlayer()
    {
        if (IsPlaying) player.Respawn(respawnPoint);
    }

    public void Win()
    {
        if (IsPlaying)
            End($"¡Nivel completado!\nTe sobraron {timeLeft:0.0} s\nPulsa R para repetir");
    }

    void End(string message)
    {
        IsPlaying = false;
        messageText.text = message;
        Time.timeScale = 0f;
    }
}
