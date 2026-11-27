using UnityEngine;
using UnityEngine.InputSystem;

public class BindingSaver : MonoBehaviour
{
    [SerializeField] InputActionAsset actions;
    const string Key = "input_bindings";

    private void Awake()
    {
        string json = PlayerPrefs.GetString(Key,"");
        if (!string.IsNullOrEmpty(json) )
            actions.LoadBindingOverridesFromJson(json);

    }

    public void Save()
    {
        PlayerPrefs.SetString(Key, actions.SaveBindingOverridesAsJson());
        PlayerPrefs.Save(); 
    }

    public void ResetAll()
    {
        actions.RemoveAllBindingOverrides();
        PlayerPrefs.DeleteKey(Key); 
    }
}
