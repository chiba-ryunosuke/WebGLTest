using UnityEngine;
using System.Collections.Generic;

public class SEManager : MonoBehaviour
{
    [SerializeField] private AudioClip[] seList;
    [SerializeField] private int audioSourcePoolSize = 10;  // 同時に鳴らせる最大数

    private List<AudioSource> audioSources = new List<AudioSource>();

    public static SEManager Instance { get; private set; }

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

        // AudioSourceをプール生成
        for (int i = 0; i < audioSourcePoolSize; i++)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            audioSources.Add(source);
        }
    }

    /// <summary>
    /// SEを再生する（多重再生対応）
    /// </summary>
    /// <param name="index">seList内のインデックス番号</param>
    public void PlaySE(int index)
    {
        if (index < 0 || index >= seList.Length)
        {
            Debug.LogWarning("SEManager: 不正なインデックスです");
            return;
        }

        foreach (AudioSource source in audioSources)
        {
            if (!source.isPlaying)
            {
                source.PlayOneShot(seList[index]);
                return;
            }
        }

        Debug.LogWarning("SEManager: 再生できるAudioSourceが足りません");
    }
}