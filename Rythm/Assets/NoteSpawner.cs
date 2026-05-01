using UnityEngine;

// NoteSpawner creates notes at the top of each lane on a beat.
// It works out exactly when each note should be hit based on how
// long it takes to fall from the spawn point to the hit zone.

public class NoteSpawner : MonoBehaviour
{
    // The note prefab to spawn (drag your Note prefab in here)
    public GameObject notePrefab;

    // The four spawn positions at the top of each lane (one per lane)
    // Lane 0 = Left, 1 = Down, 2 = Up, 3 = Right
    public Transform[] laneSpawnPoints = new Transform[4];

    // Beats per minute - controls how often notes appear
    public float bpm = 120f;

    // How fast notes fall (should match the fallSpeed on the Note prefab)
    public float noteSpeed = 5f;

    // Y position of the hit zone at the bottom of the screen
    public float hitZoneY = -3f;

    private float timeBetweenBeats;
    private float nextSpawnTime;

    void Start()
    {
        if (notePrefab == null)
        {
            Debug.LogError("NoteSpawner: Note Prefab is not assigned! Drag your Note prefab into the Inspector slot.");
            return;
        }

        for (int i = 0; i < laneSpawnPoints.Length; i++)
        {
            if (laneSpawnPoints[i] == null)
            {
                Debug.LogError("NoteSpawner: Lane Spawn Point " + i + " is not assigned in the Inspector!");
                return;
            }
        }

        timeBetweenBeats = 60f / bpm;
        nextSpawnTime = Time.time + 1f;
        Debug.Log("NoteSpawner ready. First note in 1 second.");
    }

    void Update()
    {
        if (notePrefab == null) return;

        if (Time.time >= nextSpawnTime)
        {
            SpawnNote();
            nextSpawnTime += timeBetweenBeats;
        }
    }

    void SpawnNote()
    {
        int lane = Random.Range(0, 4);

        float spawnY = laneSpawnPoints[lane].position.y;
        float distanceToHitZone = spawnY - hitZoneY;
        float travelTime = distanceToHitZone / noteSpeed;
        float beatTime = Time.time + travelTime;

        Debug.Log("Spawning note in lane " + lane + " at position " + laneSpawnPoints[lane].position);

        GameObject noteObj = Instantiate(notePrefab, laneSpawnPoints[lane].position, Quaternion.identity);

        Note note = noteObj.GetComponent<Note>();

        if (note == null)
        {
            Debug.LogError("Note prefab is missing the Note.cs script component!");
            return;
        }

        note.beatTime  = beatTime;
        note.laneIndex = lane;
        note.fallSpeed = noteSpeed;

        if (GameManager.instance == null)
        {
            Debug.LogError("GameManager.instance is null! Make sure GameManager.cs is attached to an object in the scene.");
            return;
        }

        GameManager.instance.RegisterNote(note);
    }
}
