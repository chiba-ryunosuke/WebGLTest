using UnityEngine;
using UnityEngine.SceneManagement;

public class ButtonCommandReceiver : MonoBehaviour
{
    public static void Execute(
     ButtonComandSender.CommandType command,
     string sceneName,
     GameObject targetObject,
     bool activeState,
     EnemyStats enemyStats
 )
    {
        switch (command)
        {
            case ButtonComandSender.CommandType.LoadScene:
                if (!string.IsNullOrEmpty(sceneName))
                    SceneManager.LoadScene(sceneName);
                break;

            case ButtonComandSender.CommandType.SetActive:
                if (targetObject != null)
                    targetObject.SetActive(activeState);
                break;

            case ButtonComandSender.CommandType.ToggleActive:
                if (targetObject != null)
                    targetObject.SetActive(!targetObject.activeSelf);
                break;

            case ButtonComandSender.CommandType.QuitGame:
                Application.Quit();
                break;

            case ButtonComandSender.CommandType.ReLoadScene:
                MySceneManager.Instance.ReloadScene();
                break;
            case ButtonComandSender.CommandType.Count:
                enemyStats.ClickDamage();
                break;
        }
    }
}