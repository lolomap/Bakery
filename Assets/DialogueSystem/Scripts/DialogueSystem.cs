using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class DialogueSystem : MonoBehaviour
{
    [Header("UI Elements")]
    public ScrollRect scrollView;
    public TextMeshProUGUI dialogueText;
    public Button[] optionButtons;
    public Image[] characterImages;
    public Button nextButton;
    
    [Header("Settings")]
    public string jsonFileName = "Dialogues";
    public float characterLiftHeight = 20f;
    public Color activeCharacterColor = Color.white;
    public Color inactiveCharacterColor = Color.gray;
    
    private List<DialogueEntry> dialogues;
    private DialogueEntry currentDialogue;
    private int currentDialogueId = 1;
    private Coroutine currentLiftCoroutine;
    
    private Vector2[] originalPositions;
    private Color[] originalColors;
    private Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
    
    void Start()
    {
        originalPositions = new Vector2[characterImages.Length];
        originalColors = new Color[characterImages.Length];
        
        for (int i = 0; i < characterImages.Length; i++)
        {
            originalPositions[i] = characterImages[i].rectTransform.anchoredPosition;
            originalColors[i] = characterImages[i].color;
        }
        
        LoadDialogue();
        ShowDialogue(currentDialogueId);
        
        nextButton.onClick.AddListener(OnNextButtonClick);
        for (int i = 0; i < optionButtons.Length; i++)
        {
            int index = i;
            optionButtons[i].onClick.AddListener(() => OnOptionClick(index));
        }
    }
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            OnNextButtonClick();
        }
    }
    
    void LoadDialogue()
    {
        TextAsset jsonFile = Resources.Load<TextAsset>(jsonFileName);
        if (jsonFile != null)
        {
            DialogueData data = JsonUtility.FromJson<DialogueData>(jsonFile.text);
            dialogues = data.dialogues;
        }
        else
        {
            Debug.LogError("JSON файл не найден в папке Resources!");
        }
    }
    
    void ShowDialogue(int dialogueId)
    {
        currentDialogue = dialogues.Find(d => d.id == dialogueId);
        
        if (currentDialogue == null)
        {
            Debug.LogWarning("Диалог с ID " + dialogueId + " не найден");
            return;
        }
        
        dialogueText.text = currentDialogue.text;
        
        UpdateCharacterImages(currentDialogue.characterImage, currentDialogue.character);
        
        UpdateOptionButtons(currentDialogue.options);
        
        AnimateSpeakingCharacter(currentDialogue.character);
        
        StartCoroutine(ScrollToTop());
    }
    
    void UpdateCharacterImages(string spritePath, string characterName)
    {
        if (!string.IsNullOrEmpty(spritePath))
        {
            Sprite newSprite = null;
            
            if (spriteCache.ContainsKey(spritePath))
            {
                newSprite = spriteCache[spritePath];
            }
            else
            {
                newSprite = Resources.Load<Sprite>(spritePath);
                if (newSprite != null)
                {
                    spriteCache[spritePath] = newSprite;
                }
            }
            
            if (newSprite != null)
            {
                foreach (Image img in characterImages)
                {
                    if (img.gameObject.name == characterName)
                    {
                        img.sprite = newSprite;
                        break;
                    }
                }
            }
            else
            {
                Debug.LogWarning("Спрайт не найден по пути: " + spritePath);
            }
        }
    }
    
    void UpdateOptionButtons(List<DialogueOption> options)
    {
        foreach (Button btn in optionButtons)
        {
            btn.gameObject.SetActive(false);
        }
        
        for (int i = 0; i < options.Count && i < optionButtons.Length; i++)
        {
            optionButtons[i].gameObject.SetActive(true);
            TextMeshProUGUI btnText = optionButtons[i].GetComponentInChildren<TextMeshProUGUI>();
            if (btnText != null)
            {
                btnText.text = options[i].text;
            }
        }
    }
    
    void OnOptionClick(int buttonIndex)
    {
        if (buttonIndex < currentDialogue.options.Count)
        {
            int nextId = currentDialogue.options[buttonIndex].nextId;
            ShowDialogue(nextId);
        }
    }
    
    void OnNextButtonClick()
    {
        if (currentDialogue.options.Count > 0)
        {
            DialogueOption nextOption = currentDialogue.options.Find(o => o.text == "Дальше");
            
            if (nextOption != null)
            {
                ShowDialogue(nextOption.nextId);
            }
            else
            {
                ShowDialogue(currentDialogue.options[0].nextId);
            }
        }
    }
    
    void AnimateSpeakingCharacter(string characterName)
    {
        if (currentLiftCoroutine != null)
        {
            StopCoroutine(currentLiftCoroutine);
        }
        
        for (int i = 0; i < characterImages.Length; i++)
        {
            characterImages[i].rectTransform.anchoredPosition = originalPositions[i];
            characterImages[i].color = inactiveCharacterColor;
        }
        
        for (int i = 0; i < characterImages.Length; i++)
        {
            if (characterImages[i].gameObject.name == characterName)
            {
                currentLiftCoroutine = StartCoroutine(LiftCharacter(characterImages[i], i));
                break;
            }
        }
    }
    
    IEnumerator LiftCharacter(Image character, int characterIndex)
    {
        Vector2 startPos = originalPositions[characterIndex];
        Vector2 targetPos = startPos + new Vector2(0, characterLiftHeight);
        Color targetColor = activeCharacterColor;
        
        float duration = 0.2f;
        float elapsed = 0;
        
        while (elapsed < duration)
        {
            float t = elapsed / duration;
            character.rectTransform.anchoredPosition = Vector2.Lerp(startPos, targetPos, t);
            character.color = Color.Lerp(inactiveCharacterColor, targetColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        
        character.rectTransform.anchoredPosition = targetPos;
        character.color = targetColor;
    }
    
    IEnumerator ScrollToTop()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();
        scrollView.verticalNormalizedPosition = 1f;
        Canvas.ForceUpdateCanvases();
    }
}