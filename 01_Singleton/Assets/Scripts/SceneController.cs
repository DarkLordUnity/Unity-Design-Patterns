using UnityEngine;

// 1 Сначала мы добавляем пространство имен UnityEngine.UI, используя директиву using, для доступа к классу Button.
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    // 2 Далее мы объявляем переменную Button, чтобы связать ее с нашей кнопкой Canvas на панели Inspector.
    public Button start;

    void Start()
    {
        // 3 Наконец, мы назначаем метод StartGame нашего GenericManager на событие OnClick кнопки Start, которое создает экземпляр одиночки, когда на него ссылаются в методе Awake.
        start.onClick.AddListener(GenericManager.Instance.StartGame);
    }
}
