using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using UnityEngine.SceneManagement;

public class TextOfTimerManager : MonoBehaviour
{
    int limit;
    int count = 0;

    void Start()
    {
        StartTimer(90);
    }
    void StartTimer(int _limit)
    {
        limit = _limit;
        StartCoroutine(DelayCountTime());
    }
    IEnumerator DelayCountTime()
    {
        while (count < limit)
        {
            yield return new WaitForSeconds(1);

            count++;
        }
    }

    void Update()
    {
        if(count == limit)
        {
            StartCoroutine(LoadSceneAsync("Universe"));
        }
    }

    IEnumerator LoadSceneAsync(string sceneName)
    {
        SceneManager.UnloadSceneAsync("Ocean");

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);

        while(!asyncLoad.isDone)
        {
            yield return null;
        }
    }
}
