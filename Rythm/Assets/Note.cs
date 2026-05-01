using UnityEngine;

// Note.cs controls a single note falling down a lane.
// It knows when it should be hit (beatTime), moves downward,
// and checks timing accuracy when the player presses the correct key.

public class Note : MonoBehaviour
{
    // The exact game time (in seconds) when this note should be hit
    public float beatTime;

    // Which lane this note belongs to (0 = left, 1 = down, 2 = up, 3 = right)
    public int laneIndex;

    // How fast the note falls down the screen
    public float fallSpeed = 5f;

    // Flags to prevent the note being hit or missed more than once
    private bool hasBeenHit = false;
    private bool hasMissed = false;

    // Public flag so GameManager knows this note is done and can skip it
    public bool isFinished = false;

    // Timing windows (in seconds) - smaller = stricter
    private float perfectWindow = 0.05f;
    private float goodWindow    = 0.10f;
    private float okWindow      = 0.17f;

    void Update()
    {
        // Move the note downward every frame
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;

        // If the note goes past the ok window without being hit, it's a miss
        if (!hasBeenHit && !hasMissed && Time.time > beatTime + okWindow)
        {
            Miss();
        }
    }

    // Called by GameManager when the player presses the correct lane key
    public void TryHit()
    {
        // Ignore if already dealt with
        if (hasBeenHit || hasMissed) return;

        // Work out how far off the player was from the perfect hit time
        float timeDifference = Mathf.Abs(Time.time - beatTime);

        string rating;

        if (timeDifference <= perfectWindow)
            rating = "Perfect";
        else if (timeDifference <= goodWindow)
            rating = "Good";
        else if (timeDifference <= okWindow)
            rating = "OK";
        else
            rating = "Miss"; // Pressed too early or too late

        hasBeenHit = true;
        isFinished = true;

        // Tell the score manager what happened
        ScoreManager.instance.RegisterHit(rating);

        // Show the hit feedback text on screen
        UIManager.instance.ShowHitFeedback(rating);

        // Remove the note from the screen
        Destroy(gameObject);
    }

    // Called automatically when the note passes the hit zone unplayed
    void Miss()
    {
        hasMissed = true;
        isFinished = true;
        ScoreManager.instance.RegisterHit("Miss");
        UIManager.instance.ShowHitFeedback("Miss");
        Destroy(gameObject);
    }
}

