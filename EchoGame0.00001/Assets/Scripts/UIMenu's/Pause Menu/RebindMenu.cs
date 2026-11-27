using UnityEngine;
using UnityEngine.InputSystem;

public class RebindMenu : MonoBehaviour
{
    [SerializeField] InputActionAsset actions;
    [SerializeField] string actionMapName = "Player";
    [SerializeField] RebindRow rowPrefab;
    [SerializeField] Transform content;
    [SerializeField] BindingSaver saver;

    private void Start()
    {
        var map = actions.FindActionMap(actionMapName);

        if (map == null)
        {
            Debug.LogError($"No action map named '{actionMapName}' found in {actions.name}");
            return;
        }
        
        foreach (var action in map.actions)
        {
            for (int i = 0; i < action.bindings.Count; i++)
            {
                var b = action.bindings[i];
                if (b.isComposite) continue;
                if(!b.groups.Contains("Keyboard&Mouse") && ! string.IsNullOrEmpty(b.groups))
                        continue;

                string label = b.isPartOfComposite
                    ? $"{action.name} ({b.name})"
                    : action.name;

                var row = Instantiate(rowPrefab, content);
                row.Setup(action, i, label, saver); 
            }
        }
    }

    public void OnResetAllClicked()
    {
        saver.ResetAll();
        foreach (Transform child in content) Destroy(child.gameObject);
        Start();
    }
}
