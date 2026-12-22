using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Level1PuzzleChecker : MonoBehaviour
{
    public static Level1PuzzleChecker Instance { get; private set; }

    [Header("Next Level")]
    [SerializeField] private string nextSceneName = "Level2";
    [SerializeField] private float delayBeforeLoad = 0.8f;

    [Header("Pieces")]
    [SerializeField] private int totalPieces = 4;

    private int correctCount = 0;
    private bool isTransitioning = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    // Gọi khi mảnh ghép được đặt đúng vị trí
    public void SetPieceMatched(bool matched)
    {
        if (isTransitioning) return;

        correctCount += matched ? 1 : -1;
        correctCount = Mathf.Clamp(correctCount, 0, totalPieces);
        Debug.Log($"[Level1] matched={matched} -> {correctCount}/{totalPieces}");

        if (correctCount >= totalPieces)
        {
            isTransitioning = true;
            StartCoroutine(LoadNextLevel());
        }
    }

    private IEnumerator LoadNextLevel()
    {
        yield return new WaitForSeconds(delayBeforeLoad);
        SceneManager.LoadScene(nextSceneName);
    }
}