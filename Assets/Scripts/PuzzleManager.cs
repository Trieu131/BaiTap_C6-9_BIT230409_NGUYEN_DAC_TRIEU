using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

[Serializable]
public class PuzzleLevel
{
    public string levelName = "Màn 1";
    public int rows = 3;
    public int cols = 3;
    public float gap = 0f; // 0 = khít sát nhau, > 0 mới tách nhẹ
    public Vector2 boardCenter = new Vector2(0f, 0.5f);
    public Vector2 scatterMin = new Vector2(-4.5f, -4.2f);
    public Vector2 scatterMax = new Vector2(4.5f, -2.2f);
    public List<Sprite> sprites = new List<Sprite>();
}

public class PuzzleManager : MonoBehaviour
{
    [Header("Levels")]
    public List<PuzzleLevel> levels = new List<PuzzleLevel>();
    public int currentLevelIndex = 0;

    [Header("References")]
    public GameObject slotPrefab;
    public GameObject piecePrefab;

    [Header("Auto Check")]
    public bool autoCheckOnPieceDrop = true;
    public float minTolerance = 0.25f;

    [Header("UI & End")]
    public TMP_Text statusText;
    public TMP_Text levelText;
    public GameObject completeBanner;       // Hiện khi qua màn 1
    public GameObject winPanel;             // Dự phòng nếu không dùng scene riêng
    public Image finalArtworkImage;         // Dự phòng nếu không dùng scene riêng
    public Sprite finalArtworkSprite;       // Sprite ảnh nguyên vẹn
    public float nextLevelDelay = 1.2f;
    public string clearedSceneName = "Victory";
    public string mainMenuSceneName = "MainMenu";

    [Header("Controls")]
    public bool allowRestartHotkeyR = true;

    private readonly List<Vector2> targetPositions = new List<Vector2>();
    private readonly List<PuzzlePiece> spawnedPieces = new List<PuzzlePiece>();
    private Vector2 currentCellSize = Vector2.one;
    private bool isTransitioning = false;
    private Coroutine transitionRoutine;

    private void Start()
    {
        Time.timeScale = 1f;

        if (completeBanner != null) completeBanner.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (finalArtworkImage != null) finalArtworkImage.gameObject.SetActive(false);

        LoadLevel(currentLevelIndex);
    }

    private void Update()
    {
        if (allowRestartHotkeyR && Input.GetKeyDown(KeyCode.R))
        {
            RestartFromBeginning();
        }
    }

    public void LoadLevel(int index)
    {
        if (levels == null || levels.Count == 0)
        {
            SetStatus("Chưa cấu hình màn chơi nào.");
            return;
        }

        if (transitionRoutine != null)
        {
            StopCoroutine(transitionRoutine);
            transitionRoutine = null;
        }

        isTransitioning = false;
        if (completeBanner != null) completeBanner.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (finalArtworkImage != null) finalArtworkImage.gameObject.SetActive(false);

        currentLevelIndex = Mathf.Clamp(index, 0, levels.Count - 1);
        PuzzleLevel lvl = levels[currentLevelIndex];

        ClearBoard();

        int rows = Mathf.Max(1, lvl.rows);
        int cols = Mathf.Max(1, lvl.cols);

        Sprite sampleSprite = null;
        foreach (Sprite s in lvl.sprites)
        {
            if (s != null) { sampleSprite = s; break; }
        }

        Vector2 pieceSize = sampleSprite != null ? (Vector2)sampleSprite.bounds.size : Vector2.one;
        float stepX = pieceSize.x + lvl.gap;
        float stepY = pieceSize.y + lvl.gap;
        currentCellSize = new Vector2(stepX, stepY);

        float startX = lvl.boardCenter.x - (cols - 1) * stepX * 0.5f;
        float startY = lvl.boardCenter.y + (rows - 1) * stepY * 0.5f;

        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                Vector2 pos = new Vector2(startX + c * stepX, startY - r * stepY);
                targetPositions.Add(pos);

                if (slotPrefab != null)
                {
                    GameObject slot = Instantiate(slotPrefab, pos, Quaternion.identity, transform);
                    slot.name = $"Slot_{r}_{c}";
                    FitSlotToPiece(slot, pieceSize);
                }
            }
        }

        int totalCells = rows * cols;
        int countToSpawn = Mathf.Min(totalCells, lvl.sprites.Count);

        List<int> indices = new List<int>();
        for (int i = 0; i < countToSpawn; i++) indices.Add(i);
        for (int i = 0; i < indices.Count; i++)
        {
            int rand = UnityEngine.Random.Range(i, indices.Count);
            (indices[i], indices[rand]) = (indices[rand], indices[i]);
        }

        for (int k = 0; k < countToSpawn; k++)
        {
            int id = indices[k];
            if (lvl.sprites[id] == null) continue;

            Vector2 randomPos = new Vector2(
                UnityEngine.Random.Range(lvl.scatterMin.x, lvl.scatterMax.x),
                UnityEngine.Random.Range(lvl.scatterMin.y, lvl.scatterMax.y)
            );

            GameObject pieceObj = Instantiate(piecePrefab, randomPos, Quaternion.identity, transform);
            pieceObj.transform.localScale = Vector3.one;

            BoxCollider2D col = pieceObj.GetComponent<BoxCollider2D>();
            if (col != null)
            {
                col.size = pieceSize;
                col.offset = Vector2.zero;
            }

            PuzzlePiece piece = pieceObj.GetComponent<PuzzlePiece>();
            if (piece != null)
            {
                piece.Init(lvl.sprites[id], targetPositions[id], this, id);
                spawnedPieces.Add(piece);
            }
        }

        if (levelText != null)
        {
            string label = string.IsNullOrEmpty(lvl.levelName) ? $"Màn {currentLevelIndex + 1}" : lvl.levelName;
            levelText.text = $"{label} ({currentLevelIndex + 1}/{levels.Count})";
        }

        SetStatus("Xếp xong màn hiện tại để tiếp tục.");
    }

    private void FitSlotToPiece(GameObject slot, Vector2 pieceSize)
    {
        SpriteRenderer sr = slot.GetComponent<SpriteRenderer>();
        if (sr != null && sr.sprite != null)
        {
            Vector2 slotRaw = sr.sprite.bounds.size;
            if (slotRaw.x > 0.0001f && slotRaw.y > 0.0001f)
            {
                slot.transform.localScale = new Vector3(
                    pieceSize.x / slotRaw.x,
                    pieceSize.y / slotRaw.y,
                    1f
                );
                return;
            }
        }
        slot.transform.localScale = new Vector3(pieceSize.x, pieceSize.y, 1f);
    }

    public Vector2 GetNearestSlotPosition(Vector2 currentPos, float maxDistance, out bool snapped)
    {
        snapped = false;
        Vector2 bestPos = currentPos;
        float bestDist = maxDistance;

        foreach (Vector2 slotPos in targetPositions)
        {
            float d = Vector2.Distance(currentPos, slotPos);
            if (d <= bestDist)
            {
                bestDist = d;
                bestPos = slotPos;
                snapped = true;
            }
        }
        return bestPos;
    }

    public void OnPieceDropped()
    {
        if (!autoCheckOnPieceDrop || isTransitioning) return;
        CheckCompletion();
    }

    public void CheckCompletion()
    {
        if (isTransitioning || spawnedPieces.Count == 0) return;

        float tolerance = Mathf.Max(minTolerance, Mathf.Min(currentCellSize.x, currentCellSize.y) * 0.25f);
        int correctCount = 0;

        foreach (PuzzlePiece piece in spawnedPieces)
        {
            if (piece != null && piece.IsAtCorrectSlot(tolerance))
            {
                correctCount++;
            }
        }

        if (correctCount == spawnedPieces.Count)
        {
            isTransitioning = true;
            transitionRoutine = StartCoroutine(HandleLevelCompletedRoutine());
        }
        else
        {
            SetStatus($"Đã khớp {correctCount}/{spawnedPieces.Count} mảnh.");
        }
    }

    private IEnumerator HandleLevelCompletedRoutine()
    {
        bool hasNextLevelInList = currentLevelIndex + 1 < levels.Count;

        if (hasNextLevelInList)
        {
            SetStatus("Hoàn thành màn 1! Đang sang màn 2...");
            if (completeBanner != null) completeBanner.SetActive(true);

            yield return new WaitForSeconds(nextLevelDelay);

            if (completeBanner != null) completeBanner.SetActive(false);
            LoadLevel(currentLevelIndex + 1);
        }
        else
        {
            SetStatus("Chúc mừng! Đang chuyển sang Victory...");
            if (completeBanner != null) completeBanner.SetActive(false);

            yield return new WaitForSeconds(nextLevelDelay * 0.5f);

            if (!string.IsNullOrWhiteSpace(clearedSceneName)
                && SceneManager.GetActiveScene().name != clearedSceneName)
            {
                SceneManager.LoadScene(clearedSceneName);
                yield break;
            }

            if (finalArtworkImage != null)
            {
                if (finalArtworkSprite != null) finalArtworkImage.sprite = finalArtworkSprite;
                finalArtworkImage.gameObject.SetActive(true);
            }

            if (winPanel != null) winPanel.SetActive(true);
        }
    }

    public void RestartFromBeginning()
    {
        Time.timeScale = 1f;
        LoadLevel(0);
    }

    public void RestartCurrentLevel()
    {
        Time.timeScale = 1f;
        LoadLevel(currentLevelIndex);
    }

    public void LoadMainMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    private void ClearBoard()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Destroy(transform.GetChild(i).gameObject);
        }
        targetPositions.Clear();
        spawnedPieces.Clear();
    }

    private void SetStatus(string msg)
    {
        Debug.Log(msg);
        if (statusText != null) statusText.text = msg;
    }
}