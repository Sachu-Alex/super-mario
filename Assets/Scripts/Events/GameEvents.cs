using UnityEngine;
using System;

/// <summary>
/// Central static event bus – decouples all major game systems.
/// </summary>
public static class GameEvents
{
    // Score & Coins
    public static event Action<int>    OnScoreChanged;
    public static event Action<int>    OnCoinCollected;

    // Player
    public static event Action<int>    OnPlayerHealthChanged;
    public static event Action<int>    OnPlayerLivesChanged;
    public static event Action         OnPlayerDied;
    public static event Action         OnPlayerRespawned;

    // Level
    public static event Action         OnLevelStarted;
    public static event Action         OnLevelCompleted;
    public static event Action         OnCheckpointReached;
    public static event Action         OnGameOver;
    public static event Action         OnGamePaused;
    public static event Action         OnGameResumed;

    // PowerUps
    public static event Action<string> OnPowerUpCollected;

    // Raise helpers
    public static void RaiseScoreChanged(int score)              => OnScoreChanged?.Invoke(score);
    public static void RaiseCoinCollected(int total)             => OnCoinCollected?.Invoke(total);
    public static void RaisePlayerHealthChanged(int health)      => OnPlayerHealthChanged?.Invoke(health);
    public static void RaisePlayerLivesChanged(int lives)        => OnPlayerLivesChanged?.Invoke(lives);
    public static void RaisePlayerDied()                         => OnPlayerDied?.Invoke();
    public static void RaisePlayerRespawned()                    => OnPlayerRespawned?.Invoke();
    public static void RaiseLevelStarted()                       => OnLevelStarted?.Invoke();
    public static void RaiseLevelCompleted()                     => OnLevelCompleted?.Invoke();
    public static void RaiseCheckpointReached()                  => OnCheckpointReached?.Invoke();
    public static void RaiseGameOver()                           => OnGameOver?.Invoke();
    public static void RaiseGamePaused()                         => OnGamePaused?.Invoke();
    public static void RaiseGameResumed()                        => OnGameResumed?.Invoke();
    public static void RaisePowerUpCollected(string type)        => OnPowerUpCollected?.Invoke(type);
}
