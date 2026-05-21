using UnityEngine;
using UnityEngine.UI;

public class CustomNightScreen : MonoBehaviour {
    private static NightShiftData customNightData;

    [SerializeField] private UIEnum doormanLevel;
    [SerializeField] private UIEnum technicianLevel;
    [SerializeField] private UIEnum flockLevel;
    [SerializeField] private UIEnum chefLevel;
    [SerializeField] private UIEnum thiefLevel;
    [Space] 
    [SerializeField] private Button startButton;
    [SerializeField] private Button maxModeButton;

    private void Awake() {
        if (customNightData == null || customNightData.IsNull()) {
            customNightData = ScriptableObject.CreateInstance(typeof(NightShiftData)) as NightShiftData;
            customNightData.levelIndex = 10;
            customNightData.startingAI = new[] {
                new NightShiftData.AILevelData() { ThreatType = ThreatType.Doorman },
                new NightShiftData.AILevelData() { ThreatType = ThreatType.Technician },
                new NightShiftData.AILevelData() { ThreatType = ThreatType.Flock },
                new NightShiftData.AILevelData() { ThreatType = ThreatType.Chef },
                new NightShiftData.AILevelData() { ThreatType = ThreatType.Thief },
            };
        }
        else {
            doormanLevel.Set(customNightData.startingAI[0].Level);
            technicianLevel.Set(customNightData.startingAI[1].Level);
            flockLevel.Set(customNightData.startingAI[2].Level);
            chefLevel.Set(customNightData.startingAI[3].Level);
            thiefLevel.Set(customNightData.startingAI[4].Level);
        }
        
        doormanLevel.OnIndexChanged.AddListener(value => ChangeLevelValue(value, 0));
        technicianLevel.OnIndexChanged.AddListener(value => ChangeLevelValue(value, 1));
        flockLevel.OnIndexChanged.AddListener(value => ChangeLevelValue(value, 2));
        chefLevel.OnIndexChanged.AddListener(value => ChangeLevelValue(value, 3));
        thiefLevel.OnIndexChanged.AddListener(value => ChangeLevelValue(value, 4));
        
        startButton.onClick.AddListener(StartCustomNight);
        maxModeButton.onClick.AddListener(SetMaxMode);
    }

    private void OnDestroy() {
        doormanLevel.OnIndexChanged.RemoveAllListeners();
        technicianLevel.OnIndexChanged.RemoveAllListeners();
        flockLevel.OnIndexChanged.RemoveAllListeners();
        chefLevel.OnIndexChanged.RemoveAllListeners();
        thiefLevel.OnIndexChanged.RemoveAllListeners();
        
        startButton.onClick.RemoveAllListeners();
    }

    private void ChangeLevelValue(int value, int enemyIndex) {
        customNightData.startingAI[enemyIndex].Level = value;
    }
    
    private void StartCustomNight() {
        LevelLoading.NightShiftData = customNightData;
        LevelLoading.LoadScene(Scene.NightShift);
    }
    
    private void SetMaxMode() {
        doormanLevel.Set(20);
        ChangeLevelValue(20, 0);
        technicianLevel.Set(20);
        ChangeLevelValue(20, 1);
        flockLevel.Set(20);
        ChangeLevelValue(20, 2);
        chefLevel.Set(20);
        ChangeLevelValue(20, 3);
        thiefLevel.Set(20);
        ChangeLevelValue(20, 4);
    }
}