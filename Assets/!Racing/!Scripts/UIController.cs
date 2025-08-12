using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    private const string RaceNumberText = "Номер заезда: ";

    [SerializeField] private TMP_Text _raceNumberText;

    [SerializeField] private Button _startButton;
    [SerializeField] private Button _finishButton;
    [SerializeField] private Button _restartButton;

    public event Action GameStarted;

    private void OnEnable()
    {
        _startButton.onClick.AddListener(OnStartButtonClick);
        _finishButton.onClick.AddListener(OnRestartButtonClick);
        _restartButton.onClick.AddListener(OnRestartButtonClick);
    }

    private void OnDisable()
    {
        _startButton.onClick.RemoveAllListeners();
        _finishButton.onClick.RemoveAllListeners();
        _restartButton.onClick.RemoveAllListeners();
    }

    public void ShowRestartButton()
    {
        GameStarted?.Invoke();
        _restartButton.gameObject.SetActive(true);
    }

    public void ShowNextRaceButton()
    {
        _finishButton.gameObject.SetActive(true);
    }

    public void ShowRaceNumber(int number)
    {
        _raceNumberText.text = RaceNumberText + number;
    }

    private void OnStartButtonClick()
    {
        _startButton.gameObject.SetActive(false);
        GameStarted?.Invoke();
    }

    private void OnRestartButtonClick()
    {
        SceneManager.LoadScene(0);
    }
}