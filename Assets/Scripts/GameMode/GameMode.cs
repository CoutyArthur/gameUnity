using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class GameMode : MonoBehaviour
{

    [SerializeField] private TargetSpawn targetSpawn;
    [SerializeField] private int nbTarget = 10;
    [SerializeField] private float minDistance = (float)0.2;
    [SerializeField] private int maxAttempts = 20;

    private readonly List<GameObject> targets = new List<GameObject>();
    private int minutes;
    private int seconds;
    private int beforeSec = 0;

    public bool KillThemAllMode(bool startKillThemAll)
    {
        if(startKillThemAll)
        {
            ClearTargets();
            for (int i = 0; i < nbTarget; i++)
            {
                TrySpawnTarget();
            }
        }

        targets.RemoveAll(t => t == null);
        if(targets.Count == 0 )
        {
            return true;
        }
        return false;
    }

    public bool LimitedTimeMode(bool startLimitedTime)
    {
        if(startLimitedTime)
        {
            ClearTargets();
        }
        targets.RemoveAll(t => t == null);
        if (seconds < 20 || minutes < 1)
        {
            if (targets.Count == 0)
            {
                TrySpawnTarget();;
            }
            return false;
        }
        ClearTargets();
        return true;
    }

    private bool TrySpawnTarget()
    {
        targets.RemoveAll(t => t == null);   // purge les cibles détruites par fps.fire()

        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            Vector3 position = targetSpawn.GetRandomPosition();
            if (!IsFree(position)) continue;

            targets.Add(targetSpawn.SpawnAt(position));
            return true;
        }

        Debug.LogWarning("Aucune position libre trouvée pour la cible");
        return false;
    }

    private bool IsFree(Vector3 position)
    {
        foreach (GameObject t in targets)
            if (t != null && Vector2.Distance(t.transform.position, position) < minDistance)
                return false;
        return true;
    }

    public void ClearTargets()
    {
        foreach (GameObject t in targets)
            if (t != null) Destroy(t);
        targets.Clear();
    }


    void OnEnable()
    {
        GameManager.OnMinutesChanged += UpdateMinutes;
        GameManager.OnSecondsChanged += UpdateSeconds;
    }

    private void UpdateMinutes(int min) => minutes = min;
    private void UpdateSeconds(int sec) => seconds = sec;
}
