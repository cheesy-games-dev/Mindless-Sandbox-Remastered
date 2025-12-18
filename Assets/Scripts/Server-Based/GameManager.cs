using TMPro;
using UnityEngine;
using UnityEngine.Events;
using Game;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public string selectedGamemodeKey;
    public Gamemode selectedGamemode;
    public GameState gameState;
    public enum GameState {
        Sandbox,
        Gamemode,
    }
    private void Start() {
        instance = this;
    }

    public static void StartGamemode() {
        instance.gameState = GameState.Gamemode;
    }

    public static void EndGamemode() {
        instance.gameState = GameState.Sandbox;
    }
}