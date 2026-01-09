using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class FishingGameManager : MonoBehaviour
{

    public ScoreManager scoreManager;
    public AudioSource ui;

    [Header("Buttons")]
    public GameObject castButton;
    public GameObject pullButton;
    public GameObject touchButton;

    [Header("Slider Mini Game")]
    public Slider slider;
    public TextMeshProUGUI fastValueText;
    [Range(0.1f, 5f)] public float sliderSpeed = 1.8f;

    [Header("Catch Settings")]
    [Range(0f, 1f)] public float successZone = 0.15f; // УСПЕХ У ЛЕВОГО КРАЯ
    public GameObject winPopup;
    public GameObject losePopup;

    [Header("Timing")]
    public float minWaitTime = 2.2f;
    public float maxWaitTime = 5.5f;

    private enum GameState { ReadyToCast, WaitingForBite, CanHook, MiniGame, Result }
    private GameState currentState = GameState.ReadyToCast;

    private bool sliderActive;
    private float sliderDirection;
    private float slowValue;

    public FillImageTriple fillImageTriple;
    public Transform tool0;
    public Transform tool1;

    private void OnEnable()
    {
        ResetGame();
        fillImageTriple.ResetFill();
    }

    private void ResetGame()
    {
        StopAllCoroutines();

        tool0.gameObject.SetActive(true);
        tool1.gameObject.SetActive(false);

        castButton.SetActive(true);
        pullButton.SetActive(false);
        touchButton.SetActive(false);

        slider.gameObject.SetActive(false);
        slider.transform.parent.gameObject.SetActive(false);

        sliderActive = false;
        sliderDirection = 1f;
        slider.value = 0f;
        slowValue = 0f;

        winPopup.SetActive(false);
        losePopup.SetActive(false);

        currentState = GameState.ReadyToCast;
    }

    // ───────── Заброс ─────────
    public void OnCastButton()
    {
        ui.Play();

        castButton.SetActive(false);
        pullButton.SetActive(true);

        tool0.gameObject.SetActive(false);
        tool1.gameObject.SetActive(true);

        currentState = GameState.WaitingForBite;

        StopAllCoroutines();
        StartCoroutine(WaitForPossibleBite());
    }

    private IEnumerator WaitForPossibleBite()
    {
        float waitTime = Random.Range(minWaitTime, maxWaitTime);
        yield return new WaitForSeconds(waitTime);

        currentState = GameState.MiniGame;

        pullButton.SetActive(false);
        StartMiniGame();
    }

    // ───────── Мини-игра ─────────
    private void StartMiniGame()
    {
        slider.gameObject.SetActive(true);
        slider.transform.parent.gameObject.SetActive(true);

        touchButton.SetActive(true);
        castButton.SetActive(false);

        sliderActive = true;
        sliderDirection = 1f;
        slider.value = 0f;
        slowValue = 0f;
    }

    public void OnTouchButton()
    {
        if (!sliderActive) return;

        ui.Play();

        sliderActive = false;
        touchButton.SetActive(false);
        slider.transform.parent.gameObject.SetActive(false);

        currentState = GameState.Result;
        CheckCatchResult();
    }

    // ───────── Движение слайдера ─────────
    private void Update()
    {
        if (!sliderActive) return;

        slider.value += Time.deltaTime * sliderSpeed * sliderDirection;

        if (slider.value >= 1f)
        {
            slider.value = 1f;
            sliderDirection = -1f;
        }
        else if (slider.value <= 0f)
        {
            slider.value = 0f;
            sliderDirection = 1f;
        }

        slowValue = Mathf.MoveTowards(
            slowValue,
            slider.value,
            Time.deltaTime * sliderSpeed * 0.28f
        );

        if (fastValueText != null)
            fastValueText.text = slider.value.ToString("0.00");
    }

    // ───────── Результат ─────────
    private void CheckCatchResult()
    {
        // УСПЕХ — ЕСЛИ СЛЕВА
        bool success = slider.value <= successZone;

        if (success)
        {
            fillImageTriple.PlusOneFill();
            scoreManager.AddScore(1);
        }
        else
        {
            ui.Play();
            losePopup.SetActive(true);
        }

        StartCoroutine(BackToCastAfterDelay(2.8f));
    }

    private IEnumerator BackToCastAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        ResetGame();
    }
}
