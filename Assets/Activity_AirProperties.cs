using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using static QuizManager_AMD;

public class Activity_AirProperties : MonoBehaviour, IActivity
{
    #region UI Elements
    public GameObject instructionPanel;
    public TMP_Text instructionText;
    public GameObject observationPanel;
    public TMP_Text observationText;
    public Button okButton;
    public GameObject QuizPanel;
    public List<Question> bubbleQuestionList; // Quiz after bubbles appear

    // Arrows for each click
    public GameObject arrow1;        // First click (flip bottle)
    public GameObject arrow2;        // Second click (tilt bottle)
    public GameObject arrowNeedle;   // Click needle in second experiment
    #endregion

    #region Interaction Elements - Only Two Main Models
    public GameObject activity1Model; // Entire first experiment (bottle + tub + bubbles)
    public GameObject activity2Model; // Entire second experiment (balance + balloons + needle)

    // public GameObject clickableBottle; // Clickable object in activity1 (same for both clicks)
    // public GameObject clickableNeedle; // Clickable object in activity2

    public GameObject bubblesEffect;   // Bubbles particle/effect (child of activity1Model)
    public Animator bottleAnimator;    // Animator on activity1Model (FlipIntoWater, TiltAndBubbles)
    public Animator balanceAnimator;   // Animator on activity2Model (PunctureAndTilt)
     public YatOrbitAngleConfig labelConfig;
    public Transform targetObject;
    #endregion

    #region State Management
    private enum ActivityStep
    {
        ClickBottleFlip,
        ClickBottleTilt,
        ShowQuiz,
        ShowObservation1,
        ClickNeedle,
        ShowObservation2,
        Finished
    }

    private ActivityStep currentStep = ActivityStep.ClickBottleFlip;
    public bool isActivityTabActive = false;
    #endregion
    
    #region IActivity
    public void StartActivity()
    {
        ResetAllStates();
        isActivityTabActive = true;

        activity1Model.SetActive(true);
        activity2Model.SetActive(false);

        ShowInstruction(1);
        PlayVO(16);
        arrow1.SetActive(true);
    }

    public void ResetActivity()
    {
        ResetAllStates();
        isActivityTabActive = false;
        instructionPanel.SetActive(false);
    }

    private void ResetAllStates()
    {
        currentStep = ActivityStep.ClickBottleFlip;
        CancelInvoke();

        instructionPanel.SetActive(true);
        observationPanel.SetActive(false);
        QuizPanel.SetActive(false);
        okButton.gameObject.SetActive(false);

        arrow1.SetActive(false);
        arrow2.SetActive(false);
        arrowNeedle.SetActive(false);

        activity1Model.SetActive(false);
        activity2Model.SetActive(false);

        if (bubblesEffect) bubblesEffect.SetActive(false);
        if (bottleAnimator) bottleAnimator.Rebind();
        if (balanceAnimator) balanceAnimator.Rebind();
        if (balanceAnimator) balanceAnimator.Play("Idle");
         if (bottleAnimator) bottleAnimator.Play("Idle");
          Ykt_CameraMovement.Instance.ResetToDefault();


        ShowInstruction(1);
        PlayVO(16);
    }
    #endregion

    #region Interaction Handlers
    public void OnBottleClicked1()
    {
        if (currentStep == ActivityStep.ClickBottleFlip)
        {
            arrow1.SetActive(false);
            bottleAnimator.Play("FlipIntoWater");
             instructionPanel.SetActive(false);
            Invoke("AfterFlip", 3f); // Adjust to match your animation length
            AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
            
        }
       
    }
    public void OnBottleClicked2()
    {
        
        if (currentStep == ActivityStep.ClickBottleTilt)
        {
            arrow2.SetActive(false);
            bottleAnimator.Play("TiltAndBubbles");
            if (bubblesEffect) bubblesEffect.SetActive(true);

            Invoke("ShowQuiz", 5f);
            currentStep = ActivityStep.ShowQuiz;
            instructionPanel.SetActive(false);
            AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
            Ykt_CameraMovement.Instance.SetNewAngleAndTarget(labelConfig, targetObject);

            

        }
    }

    private void AfterFlip()
    {
        ShowInstruction(2);
        PlayVO(17);
        arrow2.SetActive(true);
        currentStep = ActivityStep.ClickBottleTilt;
    }

    public void OnNeedleClicked()
    {
        if (currentStep != ActivityStep.ClickNeedle) return;

        arrowNeedle.SetActive(false);
        balanceAnimator.Play("PunctureAndTilt");

        Invoke("ShowObservation2", 4.2f);
        currentStep = ActivityStep.ShowObservation2;
        instructionPanel.SetActive(false);
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
    }
    #endregion

    #region Flow Control
    private void ShowQuiz()
    {
        DisplayQuestion(bubbleQuestionList, OnQuizComplete);
    }

    private void OnQuizComplete()
    {
        QuizPanel.SetActive(false);
        ShowObservation(1);
        PlayVO(18);
        currentStep = ActivityStep.ShowObservation1;
        Ykt_CameraMovement.Instance.ResetToDefault();
    }

    private void ShowObservation2()
    {
        ShowObservation(2);
        PlayVO(20);
        currentStep = ActivityStep.ShowObservation2;
    }

    public void OnOkClicked()
    {
        switch (currentStep)
        {
            case ActivityStep.ShowObservation1:
                observationPanel.SetActive(false);
                instructionPanel.SetActive(true);

                activity1Model.SetActive(false);
                activity2Model.SetActive(true);

                ShowInstruction(3);
                PlayVO(19);
                arrowNeedle.SetActive(true);
                currentStep = ActivityStep.ClickNeedle;
                 Ykt_CameraMovement.Instance.ResetToDefault();
                break;

            case ActivityStep.ShowObservation2:
                observationPanel.SetActive(false);
                instructionPanel.SetActive(true);
                ShowInstruction(4);
                PlayVO(21);
                currentStep = ActivityStep.Finished;
                break;
        }
    }
    #endregion

    #region Visual Updates
    private void ShowInstruction(int num)
    {
        instructionPanel.SetActive(true);
        observationPanel.SetActive(false);
        QuizPanel.SetActive(false);

        string text = num switch
        {
            1 => "Let us perform an activity to see if air occupies space. Click on the bottle.",
            2 => "Click on the bottle to tilt.",
            3 => "Let us perform an activity to see if air has weight. Click on the needle.",
            4 => "The experiment is complete. Click on the bottom left corner of your screen for more.",
            _ => ""
        };
        instructionText.text = text;
    }

    private void ShowObservation(int num)
    {
        instructionPanel.SetActive(false);
        observationPanel.SetActive(true);
        okButton.gameObject.SetActive(true);

        string text = num switch
        {
            1 => "When the bottle is tilted, air inside it escapes as bubbles, and the water fills up the bottle, indicating that air occupies space and is present even if it is not visible.",
            2 => "The balloons were balanced on the stick, but when one of the balloons was punctured, the balance shifted. The balloon inflated with air has more weight.<br>This activity shows that air has weight.",
            _ => ""
        };
        observationText.text = text;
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
        AudioManager_AMD.instance.Play(num);
    }
    #endregion
}