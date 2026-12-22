using System.Collections;
using UnityEngine;

public class Level2PuzzleChecker : MonoBehaviour
{
    public static Level2PuzzleChecker Instance { get; private set; }

    [Header("Pieces")]
    [SerializeField] private int totalPieces = 4;
    [SerializeField] private float delayBeforeWin = 0.6f;

    [Header("UI")]
    [SerializeField] private GameObject winPanel;

    private int correctCount = 0;
    private bool isWon = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (winPanel != null)
            winPanel.SetActive(false);
    }

    public void SetPieceMatched(bool matched)
    {
        if (isWon) return;

        correctCount += matched ? 1 : -1;
        correctCount = Mathf.Clamp(correctCount, 0, totalPieces);

        if (correctCount >= totalPieces)
        {
            isWon = true;
            StartCoroutine(ShowWinAfterDelay());
        }
    }

    private IEnumerator ShowWinAfterDelay()
    {
        yield return new WaitForSeconds(delayBeforeWin);
        if (winPanel != null)
            winPanel.SetActive(true);
    }
}