
using UnityEngine;
using Unity.Services.Analytics;
using Unity.Services.Core;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.SceneManagement;

public class LevelAnalytics : MonoBehaviour
{
    private float startTime;
    private string levelName;

    async void Start()
    {
        await UnityServices.InitializeAsync();
        AnalyticsService.Instance.StartDataCollection();

        levelName = SceneManager.GetActiveScene().name;
        startTime = Time.time;
    }

    void OnDestroy()
    {
        float timeSpent = Time.time - startTime;

        if (levelName == "Level1" || levelName == "Level2")
        {
            CustomEvent levelEvent = new CustomEvent("level_time")
{
    { "level_name", levelName },
    { "time_spent_seconds", timeSpent }
};

            AnalyticsService.Instance.RecordEvent(levelEvent);

            AnalyticsService.Instance.Flush();
        }
    }
}
