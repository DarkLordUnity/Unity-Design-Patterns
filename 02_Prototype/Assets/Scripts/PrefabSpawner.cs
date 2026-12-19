using UnityEngine;

public class PrefabSpawner : MonoBehaviour
{
    //1 Сперва мы добавляем две переменные для хранения префабов врагов и фабрику прототипов для их индексации.
    public BaseEnemy OgrePrefab;
    public BaseEnemy AshKnightPrefab;
    private Factory<ICopy> factory = new Factory<ICopy>();

    // 2 Применяем метод Awake для добавления префабов врагов в список объектов фабрики прототипов.
    void Awake()
    {
        factory["Ogre"] = OgrePrefab;
        factory["Knight"] = AshKnightPrefab;
    }

    void Start()
    {
        // 3 Генерируем десять случайных типов префабов врагов с помощью цикла for.
        for (int i = 0; i < 10; i++)
        {
            // 4 Создаем локальную переменную clone (по умолчанию null) и диапазон случайных чисел для выбора префабов врагов.
            BaseEnemy clone = null;
            var random = Random.Range(1, 3); // Генерируем случайное число от 1 до 2 (включительно) для выбора между двумя типами врагов: Ogre и Knight.

            // 5 Возвращаем префаб огра Ogre или рыцаря Knight на основе случайного значения с помощью оператора switch.
            switch (random)
            {
                case 1:
                    clone = (BaseEnemy)factory["Ogre"].Copy(this.transform); //Тут мы вызываем метод Copy() на объекте factory["Ogre"], который возвращает объект типа интерфейса ICopy. Затем мы явно приводим его к типу BaseEnemy, чтобы получить доступ к его конкретным полям и методам.
                    break;
                case 2:
                    clone = (BaseEnemy)factory["Knight"].Copy(this.transform);
                    break;
            }

            // 6 Убеждаемся, что clone не является null, и вызываем Attack для каждого случайно сгенерированного клона из скрипта BaseEnemy.
            if (clone)
            {
                clone.Attack();  // Без приведения к типу BaseEnemy была бы ошибка: в ICopy нет метода Attack, если посмотри класс BaseEnemy, то там в интерфейсе ICopy нет метода Attack, поэтому нужно явно привести объект к типу BaseEnemy, чтобы вызвать метод Attack.
            }
        }
    }
}
