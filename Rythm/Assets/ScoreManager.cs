using UnityEngine;
using TMPro;

// ScoreManager handles all the scoring logic for the rhythm game.
// It keeps track of score, combo, multiplier, and hit counts.
// Other scripts call RegisterHit() to tell it what the player did.

public class ScoreManager : MonoBehaviour
{
    // Static instance so any script can access it with ScoreManager.instance
    public static ScoreManager instance;

    // --- Score tracking ---
    public int score = 0;
    public int combo = 0;
    public int multiplier = 1;
    public int maxCombo = 0;

    // --- Hit counts for end-of-round stats ---
    public int perfectCount = 0;
    public int goodCount = 0;
    public int okCount = 0;
    public int missCount = 0;

    // --- UI Text references (drag these in from the Inspector) ---
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI comboText;
    public TextMeshProUGUI multiplierText;

    void Awake()
    {
        // Set up the singleton so other scripts can find this easily
        instance = this;
    }

    void Start()
    {
        // Set the initial text values so nothing shows as "New Text" on startup
        UpdateUI();
    }

    // Call this whenever a note is hit or missed
    // rating should be "Perfect", "Good", "OK", or "Miss"
    public void RegisterHit(string rating)
    {
        int basePoints = 0;

        if (rating == "Perfect")
        {
            basePoints = 100;
            combo++;       // Perfect increments combo
            perfectCount++;
        }
        else if (rating == "Good")
        {
            basePoints = 75;
            combo++;       // Good increments combo
            goodCount++;
        }
        else if (rating == "OK")
        {
            basePoints = 50;
            // OK gives points but does NOT increment combo
            okCount++;
        }
        else if (rating == "Miss")
        {
            // Miss resets combo and multiplier back to 1
            combo = 0;
            multiplier = 1;
            missCount++;
            UpdateUI();
            return; // No points to add, so stop here
        }

        // Every 10 combo increases the multiplier by 1, capped at 8x
        // e.g. combo 10 = 2x, combo 20 = 3x, combo 70+ = 8x
        multiplier = Mathf.Clamp(1 + (combo / 10), 1, 8);

        // Track the highest combo reached during the run
        if (combo > maxCombo)
            maxCombo = combo;

        // Final score = base points multiplied by current multiplier
        score += basePoints * multiplier;

        UpdateUI();
    }

    // Updates all the score-related UI text elements
    void UpdateUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;

        if (comboText != null)
            comboText.text = "Combo: " + combo;

        if (multiplierText != null)
            multiplierText.text = "x" + multiplier;
    }
}
