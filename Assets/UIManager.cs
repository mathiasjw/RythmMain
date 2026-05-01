using UnityEngine;
using TMPro;

// UIManager controls the on-screen feedback text that appears
// when you hit or miss a note (e.g. "Perfect!", "Miss").

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    public TextMeshProUGUI hitFeedbackText;

    public float feedbackDuration = 0.5f;

    private float feedbackTimer = 0f;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        if (hitFeedbackText == null)
        {
            Debug.LogError("UIManager: Hit Feedback Text is not assigned in the Inspector!");
            return;
        }

        hitFeedbackText.text = "";
    }

    void Update()
    {
        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;

            if (feedbackTimer <= 0f && hitFeedbackText != null)
                hitFeedbackText.text = "";
        }
    }

    public void ShowHitFeedback(string rating)
    {
        if (hitFeedbackText == null) return;

        hitFeedbackText.text = rating;
        feedbackTimer = feedbackDuration;

        switch (rating)
        {
            case "Perfect": hitFeedbackText.color = Color.yellow; break;
            case "Good":    hitFeedbackText.color = Color.green;  break;
            case "OK":      hitFeedbackText.color = Color.cyan;   break;
            case "Miss":    hitFeedbackText.color = Color.red;    break;
        }
    }
}
