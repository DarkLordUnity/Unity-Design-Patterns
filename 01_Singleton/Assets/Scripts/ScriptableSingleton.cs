using UnityEngine;

// 1 Сначала мы объявляем класс-одиночку типа T, где T — объект ScriptableObject.
public class ScriptableSingleton<T> : ScriptableObject where T : ScriptableObject
{
    // 2 Далее мы добавляем приватную и публичную переменную экземпляра типа T со свойством get.
    private static T _instance;
    public static T Instance
    {
        get
        {
            // 3 Затем мы проверяем, не равен ли экземпляр значению null, и загружаем любые объекты типа T из ресурсов проекта.
            if (_instance == null)
            {
                T[] singletons = Resources.LoadAll<T>(""); //Resources.LoadAll<T>("") загружает все объекты типа T (например, GameManager) из папки Resources проекта. Если в проекте есть несколько объектов ScriptableObject типа T, они будут загружены в массив singletons. Если в проекте нет ни одного объекта ScriptableObject типа T, массив будет пустым.

                // 4 	Если экземпляр по-прежнему null или не найдено ни одного объекта ScriptableObject, выводится системное исключение (system exception).
                if (singletons == null || singletons.Length < 1)
                {
                    throw new System.Exception("No " + typeof(T).Name + " singleton objects found..."); //Если в проекте нет ни одного объекта ScriptableObject типа T (например, GameManager), выбрасывается исключение с сообщением "No GameManager singleton objects found...". Это важно, потому что мы ожидаем, что в проекте будет хотя бы один объект ScriptableObject типа T, чтобы использовать его как одиночку.
                }
                // 5 Если найдено более одного ресурса типа T, выводим отладочное сообщение.
                else if (singletons.Length > 1)
                {
                    Debug.LogWarning("More than one " + typeof(T).Name + " singleton object found..."); //Если в проекте найдено более одного объекта ScriptableObject типа T (например, GameManager), выводится предупреждение с сообщением "More than one GameManager singleton object found...". Это важно, потому что мы ожидаем, что в проекте будет только один объект ScriptableObject типа T, чтобы использовать его как одиночку.
                }

                // 6 Наконец, мы устанавливаем приватный экземпляр первому объекту в массиве ресурсов, выводим сообщение в консоль и возвращаем приватный экземпляр в свойство get.
                _instance = singletons[0];
                Debug.Log(typeof(T).Name + " singleton instance fetched!"); //Если в проекте найден хотя бы один объект ScriptableObject типа T (например, GameManager), приватный экземпляр устанавливается в первый объект в массиве singletons, и выводится сообщение в консоль с сообщением "GameManager singleton instance fetched!" - "Экземпляр GameManager singleton получен!". Это важно, потому что мы хотим использовать первый найденный объект ScriptableObject типа T как одиночку. 
            }

            return _instance;
        }
    }
}
