using System.Collections;
using Ashsvp;
using UnityEngine;
using YG;

public class EntryPoint : MonoBehaviour
{
    [SerializeField] private float _saveTimer = 3f;
    [SerializeField] private UIController _ui;
    [SerializeField] private SimcadeVehicleController _player;
    [SerializeField] private Mover _enemy;
    [SerializeField] private Transform _finish;

    private void OnEnable()
    {
        _ui.GameStarted += OnGameStarted;
    }

    private void Start()
    {
        SetRace(YG2.saves.RaceNumber);

    }

    private void OnDisable()
    {
        YG2.SaveProgress();
        _ui.GameStarted -= OnGameStarted;
    }

    private void OnGameStarted()
    {
        _player.StartGame();
        _enemy.StartMove(YG2.saves.CarPoints);
    }

    private IEnumerator SaveRoutine()
    {
        while (enabled)
        {
            if (_player.transform.position.z < 5) yield break;
            Vector3 newPoint = new Vector3(_player.transform.position.x, 0, _player.transform.position.z);
            YG2.saves.CarPoints.Add(newPoint);
            print(newPoint);
            yield return new WaitForSeconds(_saveTimer);
        }
    }

    private void SetRace(int raceNumber)
    {
        if (raceNumber == 2)
        {
            _ui.ShowRaceNumber(2);
            YG2.saves.RaceNumber = 1;
            _ui.ShowRestartButton();
            Vector3 finish = new Vector3(_finish.position.x, 0, _finish.position.z);
            YG2.saves.CarPoints.Add(finish);
        }
        else
        {
            YG2.saves.CarPoints.Clear();
            _ui.ShowRaceNumber(1);
            YG2.saves.RaceNumber = 2;
            _ui.ShowNextRaceButton();
            StartCoroutine(SaveRoutine());
        }
    }
}