using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameControllerScript : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI hiddenWord;
    [SerializeField] private TextMeshProUGUI usedLetters;
    [SerializeField] private TextMeshProUGUI attemptsLeft;
    [SerializeField] private Button submitButton;
    [SerializeField] private TMP_InputField letterInput;

    [SerializeField] private string attemptsLeftLabel = "Tentatives restantes : ";
    private int _attemptsLeftCount;
    private const int MaxErrors = 6;

    private const string WordToFind = "HYLIA";
    private const char HidingCharacter = '_';
    private char[] _guessingWord;

    private string _usedLettersList;
    
    private void InitializeGame()
    {
        _guessingWord = new string(HidingCharacter, WordToFind.Length).ToCharArray();
        hiddenWord.text = new string(_guessingWord);

        _usedLettersList = "";
        usedLetters.text = _usedLettersList;

        _attemptsLeftCount = MaxErrors;
        attemptsLeft.text = attemptsLeftLabel + _attemptsLeftCount.ToString();
        
        EmptyLetterInput();
    }

    private void EmptyLetterInput()
    {
        letterInput.text = "";
        letterInput.interactable = true;
        letterInput.ActivateInputField();
    }

    private void CheckLetterFromInput()
    {
        
    }

    private void ValidateInput()
    {
        
    }

    private void CheckGameOver()
    {
        
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InitializeGame();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
