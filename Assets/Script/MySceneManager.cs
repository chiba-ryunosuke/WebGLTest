using UnityEngine;
using UnityEngine.SceneManagement;

public class MySceneManager : MonoBehaviour
{
    public static MySceneManager Instance { get; private set; }
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void CreateInstance()
    {
        if (Instance != null) return;

        var obj = new GameObject("MySceneManager");
        obj.AddComponent<MySceneManager>();
    }
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    /// <summary>
    /// �w�肵���V�[�������[�h����
    /// </summary>
    public void LoadScene(string sceneName)
    {
        if (Application.CanStreamedLevelBeLoaded(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
        else
        {
            Debug.LogError($"�V�[�� '{sceneName}' �͑��݂��܂���B");
        }
    }
    /// <summary>
    /// �Q�[�����I������
    /// </summary>
    public void QuitGame()
    {
        // �G�f�B�^�Ŏ��s���̏ꍇ�͒�~�A�r���h��̓A�v���I��
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        Debug.Log("�Q�[�����I�����܂����B");
    }
    /// <summary>
    /// ���݂̃V�[���������[�h����
    /// </summary>
    public void ReloadScene()
    {
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }
}