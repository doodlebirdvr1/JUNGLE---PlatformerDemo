using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class InteractiveConsole : MonoBehaviour
{
    public const string ENTER_ID = "Enter";
    public const string ERASE_ID = "Erase";
    public const string CLEAR_ID = "Clear";
    public const string WITHDRAW_ID = "Withdraw";
    public const string DEPOSIT_ID = "Deposit";


    [SerializeField]
    protected List<InteractiveButton> buttons;

    // Start is called before the first frame update
    private void Start()
    {
        Initialize();
    }
    private void OnDestroy()
    {
        Despose();
    }

    protected virtual void Initialize()
    {
        foreach (InteractiveButton button in buttons)
        {
            button.OnButtonDown += HandleInteraction;
        }
    }

    protected virtual void Despose()
    {
        foreach (InteractiveButton button in buttons)
        {
            button.OnButtonDown -= HandleInteraction;
        }
    }

    protected abstract void HandleInteraction(string id);

    [ContextMenu(nameof(FindAllButtons))]
    private void FindAllButtons()
    {
        buttons.Clear();
        buttons.AddRange(GetComponentsInChildren<InteractiveButton>());
    }
}
