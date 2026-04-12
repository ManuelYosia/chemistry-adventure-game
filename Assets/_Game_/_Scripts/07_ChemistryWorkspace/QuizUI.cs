using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class QuizUI : MonoBehaviour
{
    public static QuizUI Instance;

    [Header("UI References")]
    [SerializeField] private GameObject quizPanel;
    [SerializeField] private TextMeshProUGUI questionText;
    [SerializeField] private Transform optionsContainer;
    [SerializeField] private GameObject optionButtonPrefab;

    [Header("Hint UI")]
    [SerializeField] private Button hintButton;
    [SerializeField] private GameObject hintDisplayContainer;
    [SerializeField] private TextMeshProUGUI hintText;

    private List<GameObject> activeButtons = new List<GameObject>();
    private QuestionData currentQuestion;
    private string currentHint;

    public bool IsQuizActive => quizPanel != null && quizPanel.activeSelf;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        if (quizPanel != null) quizPanel.SetActive(false);
        if (hintButton != null) hintButton.onClick.AddListener(ToggleHint);
        if (hintDisplayContainer != null) hintDisplayContainer.SetActive(false);
    }

    public void ShowQuiz(QuestionData question)
    {
        if (quizPanel == null) return;

        quizPanel.SetActive(true);
        currentQuestion = question;
        questionText.text = question.questionText;
        currentHint = question.hintText;

        if (hintButton != null) hintButton.gameObject.SetActive(false);
        if (hintDisplayContainer != null) hintDisplayContainer.SetActive(false);
        if (hintText != null) hintText.text = currentHint;

        // Clear old buttons
        foreach (var btn in activeButtons) Destroy(btn);
        activeButtons.Clear();

        // Generate new buttons
        for (int i = 0; i < question.options.Count; i++)
        {
            int index = i; // Closure
            GameObject btnObj = Instantiate(optionButtonPrefab, optionsContainer);
            activeButtons.Add(btnObj);

            TextMeshProUGUI btnText = btnObj.GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null) btnText.text = question.options[i];

            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.AddListener(() => SubmitAnswer(index));
            }
        }
        
        // Freeze player movement
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(true);
    }

    public void CloseQuiz()
    {
        if (quizPanel != null) quizPanel.SetActive(false);
        
        PlayerMovement player = FindFirstObjectByType<PlayerMovement>();
        if (player != null) player.SetFrozen(false);
    }

    private void SubmitAnswer(int index)
    {
        if (currentQuestion == null)
        {
            Debug.LogWarning("QuizUI: No question data cached!");
            return;
        }

        QuestionData current = currentQuestion;

        if (index == current.correctOptionIndex)
        {
            Debug.Log($"<color=green>QuizUI: Correct Answer!</color> For Question: {current.questionText}");
            CloseQuiz();

            if (current.completesLevelOnRightAnswer)
            {
                TaskManager.Instance.CompleteLevel();
            }
            else
            {
                TaskManager.Instance.CompleteTask();
            }
        }
        else
        {
            Debug.Log($"<color=red>QuizUI: Wrong Answer!</color> Chosen: {index}, Correct: {current.correctOptionIndex}");
            if (hintButton != null) hintButton.gameObject.SetActive(true);

            if (TimerManager.Instance != null && TaskManager.Instance.CurrentLevelData != null)
            {
                TimerManager.Instance.DeductTime(TaskManager.Instance.CurrentLevelData.penaltyAmount);
            }
        }
        // We could shake the screen or show a "Wrong" indicator
    }

    private void ToggleHint()
    {
        if (hintDisplayContainer != null)
        {
            hintDisplayContainer.SetActive(!hintDisplayContainer.activeSelf);
        }
    }
}
