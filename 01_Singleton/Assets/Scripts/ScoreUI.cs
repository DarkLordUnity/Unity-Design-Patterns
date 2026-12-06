using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    public Text score;

    void Start()
    {
        // 1 Тут мы инициализируем текстовое поле score, чтобы отобразить начальный счет игрока. Мы используем SOManager.Instance.score для доступа к статической переменной score в классе SOManager, которая хранит начальный счет игрока  public int score = 0; Результат будет выглядеть как "Score: 0" в начале игры. "Score" берется из окна Level_01 - Canvas - Score Text 
        score.text += SOManager.Instance.score;
    }

    void Update()
    {
        // 2 Тут мы обновляем текстовое поле score, чтобы отобразить текущий счет игрока. Мы используем SOManager.Instance.score для доступа к статической переменной score в классе SOManager, которая хранит текущий счет игрока.
        score.text = "Score: " + SOManager.Instance.score;
    }
}