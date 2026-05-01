using UnityEngine;
using TMPro;

// LaneInput.cs goes on each of the 4 hit zone objects at the bottom of the screen.
// It highlights the object when the player presses the correct key
// and shows a label so the player knows which key to press.
// Lane 0 = A, 1 = S, 2 = W, 3 = D

public class LaneInput : MonoBehaviour
{
    // Set this in the Inspector to match the lane (0, 1, 2, or 3)
    public int laneIndex;

    // Keys and labels are set automatically based on laneIndex
    private KeyCode laneKey;
    private string keyLabel;

    public Color normalColour  = new Color(1f, 1f, 1f, 0.3f);
    public Color pressedColour = new Color(1f, 1f, 0f, 1f);

    private Renderer rend;
    private TextMeshPro label;

    void Start()
    {
        // Automatically assign the correct key and label based on lane index
        switch (laneIndex)
        {
            case 0: laneKey = KeyCode.A; keyLabel = "A"; break;
            case 1: laneKey = KeyCode.S; keyLabel = "S"; break;
            case 2: laneKey = KeyCode.W; keyLabel = "W"; break;
            case 3: laneKey = KeyCode.D; keyLabel = "D"; break;
        }

        rend = GetComponent<Renderer>();
        if (rend != null)
            rend.material.color = normalColour;

        CreateLabel();
    }

    void CreateLabel()
    {
        // Create a 3D text object floating above the hit zone
        GameObject labelObj = new GameObject("KeyLabel");
        labelObj.transform.SetParent(transform);
        labelObj.transform.localPosition = new Vector3(0f, 1f, 0f);
        labelObj.transform.localRotation = Quaternion.identity;
        labelObj.transform.localScale    = new Vector3(1f, 1f, 1f);

        label           = labelObj.AddComponent<TextMeshPro>();
        label.text      = keyLabel;
        label.fontSize  = 12;
        label.alignment = TextAlignmentOptions.Center;
        label.color     = Color.white;

        // Make sure the text faces the camera (which is at Z = -10)
        labelObj.transform.rotation = Quaternion.LookRotation(Vector3.forward);
    }

    void Update()
    {
        if (rend == null) return;

        if (Input.GetKey(laneKey))
        {
            rend.material.color = pressedColour;
            if (label != null) label.color = Color.yellow;
        }
        else
        {
            rend.material.color = normalColour;
            if (label != null) label.color = Color.white;
        }
    }
}
