using UnityEngine;
using UnityEngine.SceneManagement;



namespace SingletonAlt // <-- Добавьте эту строку, Так как мы хотим, чтобы наш GenericManager был в пространстве имен SingletonAlt, чтобы избежать конфликтов имен с другими классами GenericManager в других пространствах имен. 
{
    public class GenericManager : MonoBehaviour
    {
        // 1 Сначала мы объявляем публичную статическую переменную для хранения единственного экземпляра Instance класса Manager. Ключевое слово static означает, что к переменной можно обращаться без создания экземпляра класса, что идеально подходит для одиночки. 
        public static GenericManager Instance;

        public int score = 0;
        public int startingLevel = 1;


        // 2 Затем мы используем метод Awake для установки экземпляра при загрузке экземпляра скрипта. 
        void Awake()
        {
            // 3 Внутри метода Awake мы проверяем, не является ли Instance значением null. Если да, мы устанавливаем Instance на данный экземпляр класса и выводим отладочное сообщение. 
            if (Instance == null)
            {
                Instance = this;
                Debug.Log("New instance initialized...");

                // 1 Тут мы используем метод DontDestroyOnLoad, чтобы сохранить объект Manager при загрузке новой сцены. Это гарантирует, что счет игрока и другие данные будут сохранены между сценами.
                DontDestroyOnLoad(this.gameObject);
            }
            // 4 Наконец, если Instance не равен текущему экземпляру класса (то есть если существует дубликат), мы уничтожаем GameObject и выводим другое отладочное сообщение. 
            else if (Instance != this)
            {
                Destroy(this.gameObject);
                Debug.Log("Existing instance found, deleting self...");
            }
        }

        public void StartGame()
        {
            Debug.Log("New game has started...");
            SceneManager.LoadScene(startingLevel);
        }
    }
} // <-- И закрывающую скобку в самом конце файла