using System.Collections.Generic;
using UnityEngine;

// Manages game localization by loading language JSON files
// Handles language switching and text retrieval with caching for performance

[System.Serializable]
public class LanguageMapping
{
    public string languageKey;
    public TextAsset jsonFile;
}

public class LocalizationSystem : MonoBehaviour
{
    [SerializeField] private string _settingsVariableName = "language";
    [SerializeField] private LanguageMapping[] languageMappings;
    
    public static event System.Action OnLanguageChanged;
    public static event System.Action OnLocalizationReady;

    private Dictionary<string, string> _localizedText = new Dictionary<string, string>();
    private bool _isReady = false;
    private SettingsSystem _settingsSystem;
    private string _currentLanguageKey = "";
    
    private List<LanguageToggle> _cachedToggles = new List<LanguageToggle>();
    private bool _togglesCached = false;

    private void Awake()
    {
        _settingsSystem = FindAnyObjectByType<SettingsSystem>();
        SettingsSystem.OnSettingsLoaded += OnSettingsReady;
        
        if (_settingsSystem?.IsLoaded == true)
            LoadInitialLanguage();
    }
    
    private void OnDestroy()
    {
        SettingsSystem.OnSettingsLoaded -= OnSettingsReady;
    }
    
    private void OnSettingsReady()
    {
        LoadInitialLanguage();
    }
    
    private void LoadInitialLanguage()
    {
        if (_settingsSystem == null) return;

        var field = typeof(SettingsSystem).GetField(_settingsVariableName);
        if (field != null)
        {
            string languageKey = (string)field.GetValue(_settingsSystem);
            
            if (!string.IsNullOrEmpty(languageKey))
            {
                LoadLanguageByKey(languageKey, false);
            }
        }
    }
    
    private TextAsset GetJsonFileByKey(string languageKey)
    {
        if (languageMappings == null) return null;
        
        for (int i = 0; i < languageMappings.Length; i++)
        {
            if (languageMappings[i].languageKey == languageKey)
                return languageMappings[i].jsonFile;
        }
        
        return null;
    }
    
    private void CacheToggles()
    {
        if (_togglesCached) return;
        
        _cachedToggles.Clear();
        LanguageToggle[] allToggles = Resources.FindObjectsOfTypeAll<LanguageToggle>();
        
        for (int i = 0; i < allToggles.Length; i++)
        {
            if (allToggles[i].gameObject.scene.isLoaded)
                _cachedToggles.Add(allToggles[i]);
        }
        
        _togglesCached = true;
    }
    
    private void UpdateToggleStates(string activeLanguageKey)
    {
        CacheToggles();
        
        for (int i = 0; i < _cachedToggles.Count; i++)
        {
            if (_cachedToggles[i] != null)
                _cachedToggles[i].SetToggleState(_cachedToggles[i].GetKeyValue() == activeLanguageKey);
        }
    }

    public void LoadLocalization(TextAsset jsonFile)
    {
        if (jsonFile == null) return;

        _localizedText.Clear();
        var rawJson = JsonUtility.FromJson<LocalizationWrapper>(jsonFile.text);
        
        if (rawJson?.entries != null)
        {
            for (int i = 0; i < rawJson.entries.Count; i++)
            {
                var entry = rawJson.entries[i];
                if (!string.IsNullOrEmpty(entry?.Key))
                    _localizedText[entry.Key] = entry.Value ?? "";
            }
        }

        _isReady = true;
        OnLanguageChanged?.Invoke();
        OnLocalizationReady?.Invoke();
    }
    
    public void LoadLanguageByKey(string languageKey)
    {
        LoadLanguageByKey(languageKey, true);
    }
    
    private void LoadLanguageByKey(string languageKey, bool updateToggles)
    {
        if (string.IsNullOrEmpty(languageKey) || languageKey == _currentLanguageKey) 
            return;
            
        TextAsset jsonFile = GetJsonFileByKey(languageKey);
        if (jsonFile != null)
        {
            _currentLanguageKey = languageKey;
            LoadLocalization(jsonFile);
            
            if (updateToggles)
                UpdateToggleStates(languageKey);
        }
    }

    public string GetText(string key)
    {
        return _localizedText.TryGetValue(key, out string value) ? value : $"[Missing: {key}]";
    }

    public bool IsReady() => _isReady;
    
    // Invalidate toggle cache when scene changes
    public void InvalidateToggleCache()
    {
        _togglesCached = false;
    }

    [System.Serializable]
    private class LocalizationWrapper
    {
        public string language;
        public string language_name;
        public List<Entry> entries;

        [System.Serializable]
        public class Entry
        {
            public string Key;
            public string Value;
        }
    }
}