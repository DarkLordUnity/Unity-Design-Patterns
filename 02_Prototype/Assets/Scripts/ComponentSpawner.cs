using UnityEngine;

public class ComponentSpawner : MonoBehaviour
{
    // 1 Тут изменилось от класса PrefabSpawner.cs к классу ComponentSpawner.cs. Вместо префабов врагов теперь мы используем компоненты Clone для клонирования врагов, а также фабрику прототипов для их индексации, котора я принимает обобщенный тип Clone. Сперва мы добавляем две переменные — для объектов с подключенным скриптом Clone и фабрику прототипов для их индексации.
    public Clone OgrePrefab;
    public Clone AshKnightPrefab;
    private Factory<Clone> factory = new Factory<Clone>();

    // 2 Далее устанавливаем префабы врагов в список объектов фабрики прототипов с помощью метода Awake.
    void Awake()
    {
        factory["Ogre"] = OgrePrefab;
        factory["Knight"] = AshKnightPrefab;
    }

    void Start()
    {
        // 3 Затем генерируем десять случайных типов префабов врагов с помощью цикла for.
        for (int i = 0; i < 10; i++)
        {
            // 4 После этого создаем локальную переменную-клон, установленную как null, и диапазон случайных чисел для выбора префабов врагов.
            BaseEnemy clonedEnemy = null;
            var random = Random.Range(1, 3);

            // 5 Далее используем оператор switch, чтобы вернуть компонент Ogre или AshKnight на основе случайного диапазона. Тут мы вызываем метод Copy() на объекте factory["Ogre"], который возвращает объект типа Clone. 
            switch (random)
            {
                case 1:
                    clonedEnemy = factory["Ogre"].Copy<Ogre>(); //Приведение к BaseEnemy происходит неявно, благодаря наследованию Ogre : BaseEnemy и AshKnight : BaseEnemy. Метод Copy() возвращает объект типа Clone, который является компонентом, а затем мы приводим его к типу BaseEnemy, чтобы получить доступ к его конкретным полям и методам.
                    break;
                case 2:
                    clonedEnemy = factory["Knight"].Copy<AshKnight>(); //Аналогично
                    break;
            }

            // 6 Наконец, убеждаемся, что clonedEnemy не является null, и вызываем метод Attack для каждого случайно сгенерированного клона из скрипта BaseEnemy.
            if (clonedEnemy)
            {
                clonedEnemy.Attack();
            }
        }
    }
}
