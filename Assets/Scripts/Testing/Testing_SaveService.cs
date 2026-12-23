using UnityEngine;
using Zenject;

public class Testing_SaveService : MonoBehaviour, ISaveable
{
    [Inject] private SaveService saveService;

    private UserData userData;

    [SerializeField] private UIRandomValue randomValue;

    public SaveType GetSaveType => SaveType.UserData;

    private void OnEnable()
    {
        randomValue.OnRandomValueChanged += RandomValueChanged;
    }

    private void OnDisable()
    {
        randomValue.OnRandomValueChanged -= RandomValueChanged;
    }

    private void Start()
    {
        LoadData();
    }

    private void RandomValueChanged(int value)
    {
        userData.TestValue = value;
        SaveData();
    }

    public void LoadData()
    {
        userData = saveService.TryGetData<UserData>(GetSaveType);

        if (userData == null)
            userData = new();

        randomValue.UpdateText(userData.TestValue.ToString());
    }

    public void SaveData()
    {
        saveService.UpdateData(GetSaveType, userData);
        saveService.Save(GetSaveType);
    }
}
