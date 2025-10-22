using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TitleScreenController : BasicScreenController
{
    [Header("Greeting Message")]
    [SerializeField] private TMP_Text greetingText;
    [SerializeField] private string greetingPattern = "Bonjour {0} !";
    [Header("Daily question")]
    [SerializeField] private QuestionRef dailyQuestionRef;
    
    public static TitleScreenController Instance { get; private set; }

    public override void Init()
    {
        base.Init();
        Instance = this;

        greetingText.text = string.Format( greetingPattern, PlayerUtils.PlayerName );
        dailyQuestionRef.SetQuestion(QuestionUtils.DailyQuestion);
        
        // startButton.onClick.AddListener( () => Show( PlayerListScreenController.Instance ) );
        // creditButton.onClick.AddListener( () => Show( CreditScreenController.Instance ) );
        // ruleButton.onClick.AddListener( () => Show( RuleScreenController.Instance ) );
    }
}