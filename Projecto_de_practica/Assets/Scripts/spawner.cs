using System.Collections;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public clock_timer clock;
    [SerializeField] private Vector3[] positions = new Vector3[5];
    [SerializeField] private GameObject[] notes = new GameObject[2];
    [Header("rhythm settings")]
    public float initial_interval = 1.0f;
    public float interval_decay = 0.05f;
    public float min_interval = 0.2f;

    void OnEnable()
    {
        clock.max_countdown = initial_interval;
        clock.on_beat += HandleBeat;
    }

    void OnDisable() => clock.on_beat -= HandleBeat;

    void HandleBeat()
    {
        SpawnNote();
        clock.max_countdown = Mathf.Max(min_interval, clock.max_countdown - interval_decay);
    }

    void SpawnNote()
    {
        var prefab = notes[Random.Range(0, notes.Length)];
        var pos = positions[Random.Range(0, positions.Length)];
        Instantiate(prefab, pos, Quaternion.identity);
    }
}