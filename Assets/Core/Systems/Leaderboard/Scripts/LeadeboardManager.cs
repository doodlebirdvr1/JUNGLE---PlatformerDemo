using PlayerServices;
using PlayerServices.Players;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LeadeboardManager : MonoBehaviour
{
    [SerializeField]
    private LeaderboardRow _rowPrefab;
    [SerializeField]
    private Transform _container;

    private List<LeaderboardRow> _rows = new List<LeaderboardRow>();

    private PlayerService _playerService;

    // Start is called before the first frame update
    void Start()
    {
        if (GameServiceManager.TryGetService(out _playerService, OnServiceFound))
        {
            OnServiceFound(_playerService);
        }
    }

    private void OnDestroy()
    {
        _playerService.OnRegistered -= AddRow;
        _playerService.OnUnregistered -= RemoveRow;
        ClearRows();
    }

    private void OnServiceFound(IService service)
    {
        if (service is PlayerService playerService)
        {
            _playerService = playerService;
            _playerService.OnRegistered += AddRow;
            _playerService.OnUnregistered += RemoveRow;
            List<PlayerControllable> playersAlreadyInGame = _playerService.GetPlayerControllables();

            foreach (PlayerControllable playerControllable in playersAlreadyInGame)
            {
                AddRow(playerControllable);
            }
        }
    }

    private void AddRow(PlayerControllable playerControllable)
    {
        LeaderboardRow row = Instantiate(_rowPrefab, _container);
        row.Initialize(playerControllable);
        row.OnScoreUpdated += Rank;
        _rows.Add(row);
        Rank();
    }

    private void RemoveRow(PlayerControllable playerControllable)
    {
        LeaderboardRow row = _rows.Find(row => row.playerControllable == playerControllable);
        if (row != null)
        {
            row.Clear();
            Destroy(row.gameObject);
            _rows.Remove(row);
        }
    }

    private void Rank()
    {
        _rows = _rows.OrderByDescending(row => row.score).ToList();
        for (int i = 0; i < _rows.Count; i++)
        {
            _rows[i].transform.SetSiblingIndex(i);
        }
    }

    private void ClearRows()
    {
        foreach (LeaderboardRow row in _rows)
        {
            row.Clear();
            Destroy(row.gameObject);
        }

        _rows.Clear();
    }
}
