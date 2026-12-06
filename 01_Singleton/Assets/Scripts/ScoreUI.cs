using UnityEngine;
using UnityEngine.UI;

public class ScoreUI : MonoBehaviour
{
    public Text score;

    void Start()
    {
        // 1 Тут мы инициализируем текстовое поле score, чтобы отобразить начальный счет игрока. Мы используем GenericManager.Instance.score для доступа к статической переменной score в классе Manager, которая хранит начальный счет игрока  public int score = 0; Результат будет выглядеть как "Score: 0" в начале игры. "Score" берется из окна Level_01 - Canvas - Score Text 
        score.text += GenericManager.Instance.score;
    }

    void Update()
    {
        // 2 Тут мы обновляем текстовое поле score, чтобы отобразить текущий счет игрока. Мы используем Manager.Instance.score для доступа к статической переменной score в классе Manager, которая хранит текущий счет игрока.
        score.text = "Score: " + GenericManager.Instance.score;
    }
}