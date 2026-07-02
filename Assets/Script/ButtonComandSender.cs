using UnityEngine;
using UnityEngine.InputSystem;

public class ButtonComandSender : MonoBehaviour
{
    public enum CommandType
    {
        LoadScene,
        ReLoadScene,
        SetActive,
        ToggleActive,
        QuitGame,
        Count
    }

    [Header("Command")]
    public CommandType command;

    [Header("LoadScenep")]
    public string sceneName;

    [Header("SetActive / ToggleActivep")]
    public GameObject targetObject;

    [Header("SetActivep")]
    public bool activeState;

    [Header("Count")]
    public EnemyStats enemyStats;
    public void Execute()
    {
        ButtonCommandReceiver.Execute(command, sceneName, targetObject, activeState, enemyStats);
    }

    public void OnExecute(InputAction.CallbackContext context)
    {
        ButtonCommandReceiver.Execute(command, sceneName, targetObject, activeState, enemyStats);
    }
}