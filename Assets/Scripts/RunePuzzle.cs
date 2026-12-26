using UnityEngine;

public sealed class RunePuzzle : MonoBehaviour
{
    public bool IsSolved { get; private set; }

    private Renderer runeRenderer;

    private void Awake()
    {
        runeRenderer = GetComponent<Renderer>();
    }

    public bool SubmitAnswer(string answer)
    {
        if (IsSolved)
        {
            return true;
        }

        if (!string.Equals(answer, "Footsteps", System.StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        IsSolved = true;
        SetSolvedVisual();
        return true;
    }

    public void Restore(bool solved)
    {
        IsSolved = solved;

        if (IsSolved)
        {
            SetSolvedVisual();
        }
    }

    private void SetSolvedVisual()
    {
        if (runeRenderer != null)
        {
            runeRenderer.material.color = new Color(0.2f, 0.9f, 1f, 1f);
        }
    }
}
