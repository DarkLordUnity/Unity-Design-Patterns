using UnityEngine;

// 1 Сначала мы добавляем пространство имен SceneManagement для работы со сценами.
using UnityEngine.SceneManagement;

// 2 Далее добавляем атрибут CreateAssetMenu и указываем имя файла и пункта меню, которые будут перечислены в подменю Assets/Create.
[CreateAssetMenu(fileName = "Game Manager", menuName = "ScriptableObjects/Game Manager")] //Этот атрибут позволяет создавать экземпляры ScriptableObject в редакторе Unity через меню Assets/Create. В данном случае, мы создаем пункт меню "Game Manager" в подменю "ScriptableObjects", который будет создавать новый объект ScriptableObject с именем файла "Game Manager". Это удобно для создания и управления объектами ScriptableObject в проекте Unity.

// 3 Затем объявляем SOManager как подкласс ScriptableSingleton типа SOManager.
public class SOManager : ScriptableSingleton<SOManager>
{
    // 4 4.	Наконец, мы добавляем переменные для счета и индекса начального уровня, а также метод для загрузки новой сцены.
    public int score = 0;
    public int startingLevel = 1;

    public void StartGame()
    {
        Debug.Log("New game has started with SO manager...");
        SceneManager.LoadScene(startingLevel);
    }
}
