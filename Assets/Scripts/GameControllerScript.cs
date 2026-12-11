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

    private char[] _guessingWord;
    private const string WordToFind = "HYLIA";
    private const char HidingCharacter = '_';

    private string _usedLettersList;

    private void InitializeGame()
    {
        _attemptsLeftCount = MaxErrors;
        attemptsLeft.text = attemptsLeftLabel + _attemptsLeftCount.ToString();

        _guessingWord = new string(HidingCharacter, WordToFind.Length).ToCharArray();
        hiddenWord.text = new string(_guessingWord);

        _usedLettersList = "";
        usedLetters.text = _usedLettersList;
        
        submitButton.onClick.AddListener(CheckLetterFromInput);
        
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
        if (ValidateInput())
        {
           if ( WordToFind.Contains(letterInput.text) )
           {
               for (int i = 0; i < WordToFind.Length; i++)
               {
                   if (WordToFind[i] == letterInput.text[0])
                   {
                       _guessingWord[i] = letterInput.text[0];
                   }
                   else
                   {
                       _guessingWord[i] = hiddenWord.text[i];
                   }
               }
               hiddenWord.text = new string(_guessingWord);
               Debug.Log(letterInput.text[0]);
               Debug.Log(hiddenWord.text);
           }
           else
           {
               _usedLettersList += letterInput.text;
               usedLetters.text = _usedLettersList;
               _attemptsLeftCount--;
               //if ...
               attemptsLeft.text = attemptsLeftLabel + _attemptsLeftCount.ToString();
               Debug.Log(_usedLettersList);
           }
        }
        EmptyLetterInput();
    }

    private bool ValidateInput()
    {
        if ( letterInput.text.Length == 1 && !_usedLettersList.Contains(letterInput.text) )
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    private void CheckGameOver()
    {
        
    }
    
    void Start()
    {
        InitializeGame();
    }
    
}
