using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static QuizManager_AMD;

public class Activity_Electroplating : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public GameObject messagePanel;
    public TMP_Text messageText;
    public Button okButton;
    public Button submitButton;
    public Button continueButton;

    public GameObject QuizPanel;
    public List<Question> Question1OnActivity1Finish; // Q1 after first message
    #endregion

    #region Interaction Elements
    public GameObject battery;               // Clickable battery model
    public GameObject copperPlate;           // Copper anode
    public GameObject ironSpoon;             // Iron cathode (spoon)
    public GameObject solution;              // Copper sulphate solution (visual)
    public GameObject currentFlowAnimator;   // Animator or particle system for current flow
    public GameObject cuPlusParticles;       // Cu²⁺ particles moving to spoon
    public GameObject so4Particles;          // SO₄²⁻ floating in solution
    public GameObject copperDissolveParticles; // Cu²⁺ coming out from copper plate

    public Animator copperPlateShrinkAnimator; // Animator to make copper plate thinner
    public Animator spoonCoatingAnimator;      // Animator to show copper deposition on spoon
    #endregion

    #region State Management
    private enum ActivityStep
    {
        ClickBattery,
        ShowMessage1,
        ShowQuestion1,
        ShowMessage2,
        Finished
    }

    private ActivityStep currentStep = ActivityStep.ClickBattery;
    public bool isActivityTabActive = false;
    #endregion

    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;
        ShowInstruction(1);
        PlayVO(1);
    }

    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
    }

    private void ResetAllStates()
    {
        currentStep = ActivityStep.ClickBattery;

        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        QuizPanel.SetActive(false);
        okButton.gameObject.SetActive(false);
        submitButton.gameObject.SetActive(false);
        continueButton.gameObject.SetActive(false);

        // Reset visuals
        if (currentFlowAnimator) currentFlowAnimator.SetActive(false);
        if (cuPlusParticles) cuPlusParticles.SetActive(false);
        if (so4Particles) so4Particles.SetActive(false);
        if (copperDissolveParticles) copperDissolveParticles.SetActive(false);

        if (copperPlateShrinkAnimator) copperPlateShrinkAnimator.Rebind();
        if (spoonCoatingAnimator) spoonCoatingAnimator.Rebind();

        ShowInstruction(1);
        PlayVO(1);
    }
    #endregion

    #region Interaction Handlers
    public void OnBatteryClicked()
    {
        if (currentStep != ActivityStep.ClickBattery) return;

        // Start current flow
        if (currentFlowAnimator) currentFlowAnimator.SetActive(true);
        if (cuPlusParticles) cuPlusParticles.SetActive(true);
        if (so4Particles) so4Particles.SetActive(true);
        if (copperDissolveParticles) copperDissolveParticles.SetActive(true);

        // Start shrinking copper plate and coating spoon
        if (copperPlateShrinkAnimator) copperPlateShrinkAnimator.Play("Shrink");
        if (spoonCoatingAnimator) spoonCoatingAnimator.Play("Coat");

        currentStep = ActivityStep.ShowMessage1;

        ShowMessage(1);
        PlayVO(2);
    }
    #endregion

    #region Flow Control
    public void OnOkMessage1Clicked()
    {
        if (currentStep != ActivityStep.ShowMessage1) return;

        messagePanel.SetActive(false);
        DisplayQuestion(Question1OnActivity1Finish, OnQuiz1Complete);
        currentStep = ActivityStep.ShowQuestion1;
    }

    private void OnQuiz1Complete()
    {
        QuizPanel.SetActive(false);
        PlayVO(3); // Feedback VO

        ShowMessage(2);
        PlayVO(4);

        // Make copper plate very thin
        if (copperPlateShrinkAnimator) copperPlateShrinkAnimator.Play("VeryThin");

        currentStep = ActivityStep.ShowMessage2;
    }

    public void OnOkMessage2Clicked()
    {
        if (currentStep != ActivityStep.ShowMessage2) return;

        messagePanel.SetActive(false);

        // Turn off current
        if (currentFlowAnimator) currentFlowAnimator.SetActive(false);
        if (cuPlusParticles) cuPlusParticles.SetActive(false);
        if (so4Particles) so4Particles.SetActive(false);
        if (copperDissolveParticles) copperDissolveParticles.SetActive(false);

        // Final spoon fully coated
        if (spoonCoatingAnimator) spoonCoatingAnimator.Play("FullyCoated");

        instructionPanel.SetActive(true);
        ShowInstruction(2);
        PlayVO(5);

        currentStep = ActivityStep.Finished;
    }
    #endregion

    #region Visual Updates
    private void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);
        messagePanel.SetActive(false);
        QuizPanel.SetActive(false);

        string text = num switch
        {
            1 => "Click on the battery to switch on the power.",
            2 => "The experiment is complete. Click on the bottom left corner of your screen for more.",
            _ => ""
        };
        instructionText.text = text;
    }

    private void ShowMessage(int num)
    {
        instructionPanel.SetActive(false);
        messagePanel.SetActive(true);
        okButton.gameObject.SetActive(true);

        string text = num switch
        {
            1 => "When an electric current is passed through the copper sulphate solution, copper sulphate dissociates into copper and sulphate. The free copper gets drawn to the electrode connected to the negative terminal of the battery and gets deposited on it.",
            2 => "From the other electrode, a copper plate, an equal amount of copper gets dissolved in the solution. Thus, the loss of copper from the solution is restored and the process continues. This means that copper gets transferred from one electrode to the other.",
            _ => ""
        };
        messageText.text = text;
    }
    #endregion

    #region Quiz System
    private void DisplayQuestion(List<Question> questionList, Action onFinish)
    {
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager_AMD>().Initialize(questionList, onFinish);
    }
    #endregion

    #region Audio
    private void PlayVO(int num)
    {
        Debug.Log($"Playing VO{num}");
        // Replace with your actual audio system
        // AudioManager.instance.Play("VO" + num);
    }
    #endregion
}