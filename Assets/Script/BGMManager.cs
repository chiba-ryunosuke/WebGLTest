using UnityEngine;

public class BGMManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip[] bgmList;

    public static BGMManager Instance { get; private set; }

    private int currentBGMIndex = -1;

    void Awake()
    {
        // シングルトン
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        PlayBGM(0);
    }
    /// <summary>
    /// 指定したBGMを再生
    /// </summary>
    /// <param name="index">bgmList内のインデックス番号</param>
    public void PlayBGM(int index)
    {
        if (index < 0 || index >= bgmList.Length)
        {
            Debug.LogWarning("BGMManager: 不正なインデックスです");
            return;
        }

        if (currentBGMIndex == index && audioSource.isPlaying)
        {
            // 既に同じBGMが鳴っているなら何もしない
            return;
        }

        audioSource.clip = bgmList[index];
        audioSource.loop = true;
        audioSource.Play();
        currentBGMIndex = index;
    }

    /// <summary>
    /// BGMを停止
    /// </summary>
    public void StopBGM()
    {
        audioSource.Stop();
        currentBGMIndex = -1;
    }
}