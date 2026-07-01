using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Activity_PotentialEnergy : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;

    [Header("Calculation Panel")]
    public GameObject calculationPanel;
    public TMP_Text pePath1Text;
    public TMP_Text pePath1Text1;
    public TMP_Text pePath2Text;
    public TMP_Text pePath2Text1;

    [Header("Observation Table")]
    public GameObject observationPanel;
    public List<Transform> tableRows = new List<Transform>();

    [Header("Buttons")]
    public Button okButton;
    public Button resetButton;
    public Button storeDataButton;

    [Header("Mass Buttons")]
    public Button mass1kgButton;
    public Button mass5kgButton;
    public Button mass10kgButton;

    [Header("Mass Button Sprites")]
    public Sprite defaultSprite;
    public Sprite selectedSprite;

    [Header("Sliders")]
    public GameObject slidersParent;
    public Slider heightSliderPath1;
    public Slider heightSliderPath2;
    public TMP_Text heightTextPath1;
    public TMP_Text heightTextPath2;

    [Header("Live PE")]
    public TMP_Text livePEPath1;
    public TMP_Text livePEPath2;

    [Header("Objects")]
    public Transform objectA;
    public Transform objectB;

    public GameObject ActivityPanel;

    [Header("Hardcoded Positions")]
    public List<Vector3> path1Positions = new List<Vector3>();
    public List<Vector3> path2Positions = new List<Vector3>();
    #endregion

    #region State Management
    private enum ActivityStep
    {
        SelectMass,
        AdjustHeights,
        ShowCalculation,
        TableFull,
        Finished
    }

    private ActivityStep currentStep = ActivityStep.SelectMass;
    private int selectedMass = 1;
    private const float g = 10f;
    private int experimentCount = 0;
    private const int maxEntries = 4;

    private bool hasAdjustedPath1 = false;
    private bool hasAdjustedPath2 = false;
    private bool hasShownStoreInstruction = false;
    private bool hasPlayedStoreVO = false;

    private float lastH1 = -1f;
    private float lastH2 = -1f;

    public bool isActivityTabActive = false;
    #endregion

    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;
        ActivityPanel.SetActive(true);

        ShowInstruction(1);
        PlayVO(17);
        EnableMassButtons(true);
    }

    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
        ActivityPanel.SetActive(false);
        instructionPanel.SetActive(false);
    }

    private void ResetAllStates()
    {
        currentStep = ActivityStep.SelectMass;
        experimentCount = 0;
        selectedMass = 1;
        hasAdjustedPath1 = false;
        hasAdjustedPath2 = false;
        hasShownStoreInstruction = false;
        hasPlayedStoreVO = false;
        lastH1 = -1f;
        lastH2 = -1f;

        instructionPanel.SetActive(true);
        calculationPanel.SetActive(false);
        observationPanel.SetActive(false);

        okButton.gameObject.SetActive(false);
        resetButton.gameObject.SetActive(false);
        storeDataButton.gameObject.SetActive(false);

        if (slidersParent) slidersParent.SetActive(false);

        heightSliderPath1.value = 0;
        heightSliderPath2.value = 0;
        heightSliderPath1.interactable = false;
        heightSliderPath2.interactable = false;

        heightTextPath1.text = "0";
        heightTextPath2.text = "0";

        ResetObjectPositions();
        ClearObservationTable();
        EnableMassButtons(true);           // Enable all mass buttons
        ResetMassButtonSprites();          // Reset all to default sprite

        if (livePEPath1) livePEPath1.text = "PE = 0 J";
        if (livePEPath2) livePEPath2.text = "PE = 0 J";
    }
    #endregion

    #region Mass Selection
    public void SelectMass(int mass)
    {
        if (currentStep != ActivityStep.SelectMass) return;

        selectedMass = mass;
        UpdateMassButtonSprites(mass);        // Update visual feedback

        EnableMassButtons(false);             // Disable all after selection

        float scale = mass switch { 1 => 0.5f, 5 => 0.65f, 10 => 0.8f, _ => 0.5f };
        if (objectA) objectA.localScale = Vector3.one * scale;
        if (objectB) objectB.localScale = Vector3.one * scale;

        if (slidersParent) slidersParent.SetActive(true);
        heightSliderPath1.interactable = true;
        heightSliderPath2.interactable = true;

        hasAdjustedPath1 = false;
        hasAdjustedPath2 = false;
        hasShownStoreInstruction = false;
        hasPlayedStoreVO = false;
        storeDataButton.gameObject.SetActive(false);

        currentStep = ActivityStep.AdjustHeights;
        ShowInstruction(2);
        PlayVO(18);
    }
    #endregion

    #region Mass Button Sprite Handling
    private void UpdateMassButtonSprites(int selectedMassValue)
    {
        ResetMassButtonSprites();

        if (selectedMassValue == 1 && mass1kgButton != null)
            mass1kgButton.image.sprite = selectedSprite;
        else if (selectedMassValue == 5 && mass5kgButton != null)
            mass5kgButton.image.sprite = selectedSprite;
        else if (selectedMassValue == 10 && mass10kgButton != null)
            mass10kgButton.image.sprite = selectedSprite;
    }

    private void ResetMassButtonSprites()
    {
        if (mass1kgButton != null && defaultSprite != null) mass1kgButton.image.sprite = defaultSprite;
        if (mass5kgButton != null && defaultSprite != null) mass5kgButton.image.sprite = defaultSprite;
        if (mass10kgButton != null && defaultSprite != null) mass10kgButton.image.sprite = defaultSprite;
    }
    #endregion

    #region Slider Handlers
    public void OnPath1SliderChanged()
    {
        if (currentStep != ActivityStep.AdjustHeights && currentStep != ActivityStep.ShowCalculation) return;

        hasAdjustedPath1 = true;
        MoveObjectToPosition(objectA, path1Positions, heightSliderPath1.value);
        heightTextPath1.text = heightSliderPath1.value.ToString("F0");
        UpdateLivePE();
        UpdateLiveCalculation();
        CheckStoreDataAvailability();
    }

    public void OnPath2SliderChanged()
    {
        if (currentStep != ActivityStep.AdjustHeights && currentStep != ActivityStep.ShowCalculation) return;

        hasAdjustedPath2 = true;
        MoveObjectToPosition(objectB, path2Positions, heightSliderPath2.value);
        heightTextPath2.text = heightSliderPath2.value.ToString("F0");
        UpdateLivePE();
        UpdateLiveCalculation();
        CheckStoreDataAvailability();
    }

    private void CheckStoreDataAvailability()
    {
        if (hasAdjustedPath1 && hasAdjustedPath2 && currentStep == ActivityStep.AdjustHeights && !hasShownStoreInstruction)
        {
            storeDataButton.gameObject.SetActive(true);
            ShowInstruction(3);
            PlayVO(19);
            hasShownStoreInstruction = true;
            hasPlayedStoreVO = false;
        }
    }
    #endregion

    private void MoveObjectToPosition(Transform obj, List<Vector3> positions, float sliderValue)
    {
        if (obj == null || positions == null || positions.Count == 0) return;
        int index = Mathf.Clamp(Mathf.RoundToInt(sliderValue), 0, positions.Count - 1);
        obj.localPosition = positions[index];
    }

    #region Live Updates
    private void UpdateLivePE()
    {
        float h1 = heightSliderPath1.value;
        float h2 = heightSliderPath2.value;
        float pe1 = selectedMass * g * h1;
        float pe2 = selectedMass * g * h2;

        if (livePEPath1) livePEPath1.text = $"PE = {pe1:F1} J";
        if (livePEPath2) livePEPath2.text = $"PE = {pe2:F1} J";
    }

    private void UpdateLiveCalculation()
    {
        float h1 = heightSliderPath1.value;
        float h2 = heightSliderPath2.value;
        float pe1 = selectedMass * g * h1;
        float pe2 = selectedMass * g * h2;

        pePath1Text.text = $"m = {selectedMass} kg, h = {h1:F1} m, g = {g} m/s²";
        pePath1Text1.text = $"PE = {selectedMass} × {g} × {h1:F1} = {pe1:F1} J";

        pePath2Text.text = $"m = {selectedMass} kg, h = {h2:F1} m, g = {g} m/s²";
        pePath2Text1.text = $"PE = {selectedMass} × {g} × {h2:F1} = {pe2:F1} J";
    }
    #endregion

    #region Store Data
    public void OnStoreDataClicked()
    {
        float h1 = heightSliderPath1.value;
        float h2 = heightSliderPath2.value;

        if (Mathf.Approximately(h1, lastH1) && Mathf.Approximately(h2, lastH2))
        {
            Debug.Log("Duplicate entry not stored.");
            return;
        }

        float pe1 = selectedMass * g * h1;
        float pe2 = selectedMass * g * h2;

        if (experimentCount >= maxEntries)
        {
            ClearObservationTable();
            experimentCount = 0;
            lastH1 = -1f;
            lastH2 = -1f;
        }

        if (experimentCount < maxEntries && experimentCount < tableRows.Count)
        {
            Transform row = tableRows[experimentCount];

            GetTextInChild(row, 0).text = selectedMass.ToString();
            GetTextInChild(row, 1).text = h1.ToString("F1");
            GetTextInChild(row, 2).text = h2.ToString("F1");
            GetTextInChild(row, 3).text = pe1.ToString("F1");
            GetTextInChild(row, 4).text = pe2.ToString("F1");

            lastH1 = h1;
            lastH2 = h2;
            experimentCount++;
        }

        calculationPanel.SetActive(true);
        observationPanel.SetActive(true);
        resetButton.gameObject.SetActive(true);
        storeDataButton.gameObject.SetActive(true);

        currentStep = ActivityStep.AdjustHeights;

        ShowInstruction(4);

        if (!hasPlayedStoreVO)
        {
            PlayVO(20);
            hasPlayedStoreVO = true;
        }
    }

    private TMP_Text GetTextInChild(Transform row, int childIndex)
    {
        if (row == null || row.childCount <= childIndex) return null;
        Transform container = row.GetChild(childIndex);
        return container.childCount > 0 ? container.GetChild(0).GetComponent<TMP_Text>() : null;
    }
    #endregion

    #region Button Handlers
    public void OnOkClicked()
    {
        calculationPanel.SetActive(false);

        if (experimentCount < maxEntries)
        {
            ResetForNextTrial();
        }
        else
        {
            currentStep = ActivityStep.TableFull;
            ShowInstruction(4);
            PlayVO(21);
        }
    }

    public void OnResetClicked()
    {
        ResetAllStates();
        StartActivity();
    }
    #endregion

    #region Reset Helpers
    private void ResetForNextTrial()
    {
        heightSliderPath1.value = 0;
        heightSliderPath2.value = 0;
        heightTextPath1.text = "0";
        heightTextPath2.text = "0";

        ResetObjectPositions();

        if (livePEPath1) livePEPath1.text = "PE = 0 J";
        if (livePEPath2) livePEPath2.text = "PE = 0 J";

        hasAdjustedPath1 = false;
        hasAdjustedPath2 = false;
        hasShownStoreInstruction = false;
        hasPlayedStoreVO = false;
        storeDataButton.gameObject.SetActive(false);

        currentStep = ActivityStep.SelectMass;
        EnableMassButtons(true);
        ResetMassButtonSprites();           // Reset sprites
        ShowInstruction(1);
        PlayVO(17);
    }

    private void ResetObjectPositions()
    {
        if (objectA && path1Positions.Count > 0) objectA.localPosition = path1Positions[0];
        if (objectB && path2Positions.Count > 0) objectB.localPosition = path2Positions[0];
    }

    private void ClearObservationTable()
    {
        foreach (Transform row in tableRows)
        {
            for (int i = 0; i < 5; i++)
            {
                TMP_Text txt = GetTextInChild(row, i);
                if (txt != null) txt.text = "";
            }
        }
    }
    #endregion

    #region Helpers
    private void EnableMassButtons(bool enable)
    {
        if (mass1kgButton) mass1kgButton.interactable = enable;
        if (mass5kgButton) mass5kgButton.interactable = enable;
        if (mass10kgButton) mass10kgButton.interactable = enable;
    }

  

    private void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);

        string text = num switch
        {
            1 => "Select the mass of the object from the options on the right.",
            2 => "Adjust the height of the object on each path using the corresponding sliders.",
            3 => "Click on the Store Data button.",
            4 => "Click on the reset button to repeat the experiment or click on the bottom left corner of your screen for more.",
            _ => ""
        };
        instructionText.text = text;
    }

    private void PlayVO(int num)
    {
        Debug.Log($"Playing VO{num}");
        AudioManager_AMD.instance.Play(num);
    }
    #endregion
}