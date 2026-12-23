using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIRandomValue : MonoBehaviour
{
    [SerializeField] private TMP_Text valueText;
    [SerializeField] private Button button;

    public event Action<int> OnRandomValueChanged;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void OnEnable()
    {
        button.onClick.AddListener(GetRandomValue);
    }

    private void OnDisable()
    {
        button.onClick.RemoveListener(GetRandomValue);
    }

    private void GetRandomValue()
    {
        int random = UnityEngine.Random.Range(0, 100);
        UpdateText(random.ToString());
        OnRandomValueChanged?.Invoke(random);
    }

    public void UpdateText(string value)
    {
        valueText.text = value;
    }
}
