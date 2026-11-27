using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class RebindRow : MonoBehaviour
{
    [SerializeField] TMP_Text actionLabel;
    [SerializeField] TMP_Text bindingLabel;
    [SerializeField] Button rebindButton;
    [SerializeField] Button resetButton;

    public static bool IsRebinding { get; private set; }

    InputAction action;
    int bindingIndex;
    BindingSaver saver;
    InputActionRebindingExtensions.RebindingOperation op;

    public void Setup(InputAction action, int bindingIndex, string label, BindingSaver saver)
    {
        this.action = action;
        this.bindingIndex = bindingIndex;
        this.saver = saver;
        actionLabel.text = label;
        rebindButton.onClick.AddListener(StartRebind);
        if (resetButton) resetButton.onClick.AddListener(ResetBinding);
        UpdateLabel();
    }

    void UpdateLabel()
    {
        bindingLabel.text = action.GetBindingDisplayString(bindingIndex);
    }

    void StartRebind()
    {
        IsRebinding = true;
        bindingLabel.text = "Press a key...";
        rebindButton.interactable = false;
        action.Disable();

        op = action.PerformInteractiveRebinding(bindingIndex)
            .WithControlsExcluding("<Mouse>/position")
            .WithControlsExcluding("<Mouse>/delta")
            .WithCancelingThrough("<Keyboard>/escape")
            .OnMatchWaitForAnother(0.1f)
            .OnComplete(o => Finish())
            .OnCancel(o => Finish())
            .Start();
    }

    void Finish()
    {
        op?.Dispose();
        op = null;
        action.Enable();
        rebindButton.interactable = true;
        UpdateLabel();
        saver.Save();
        StartCoroutine(ClearRebindFlag());
    }

    IEnumerator ClearRebindFlag()
    {
        yield return null;
        IsRebinding = false;
    }

    void ResetBinding()
    {
        action.RemoveBindingOverride(bindingIndex);
        UpdateLabel();
        saver.Save();
    }

    void OnDisable()
    {
        IsRebinding = false;
    }

    void OnDestroy() => op?.Dispose();
}
