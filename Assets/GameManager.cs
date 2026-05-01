using UnityEngine;
using System.Collections.Generic;

// GameManager handles player input and keeps track of which notes
// are currently active in each lane. When a key is pressed, it
// finds the closest note in that lane and tries to hit it.

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    // Four lists, one per lane, storing the notes currently on screen
    // Lane 0 = A, 1 = S, 2 = W, 3 = D
    private List<Note>[] laneNotes = new List<Note>[4];

    private KeyCode[] laneKeys =
    {
        KeyCode.A,
        KeyCode.S,
        KeyCode.W,
        KeyCode.D
    };

    void Awake()
    {
        instance = this;

        for (int i = 0; i < 4; i++)
            laneNotes[i] = new List<Note>();
    }

    void Update()
    {
        for (int i = 0; i < 4; i++)
        {
            if (Input.GetKeyDown(laneKeys[i]))
                PressLane(i);
        }
    }

    void PressLane(int laneIndex)
    {
        laneNotes[laneIndex].RemoveAll(n => n == null || n.isFinished);

        if (laneNotes[laneIndex].Count == 0) return;

        Note closestNote = null;
        float closestTimeDiff = float.MaxValue;

        foreach (Note note in laneNotes[laneIndex])
        {
            float diff = Mathf.Abs(Time.time - note.beatTime);
            if (diff < closestTimeDiff)
            {
                closestTimeDiff = diff;
                closestNote = note;
            }
        }

        if (closestNote != null)
        {
            laneNotes[laneIndex].Remove(closestNote);
            closestNote.TryHit();
        }
    }

    public void RegisterNote(Note note)
    {
        laneNotes[note.laneIndex].Add(note);
    }
}
