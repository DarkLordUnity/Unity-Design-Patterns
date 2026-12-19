using UnityEngine;


// 1 Сперва мы добавляем публичный интерфейс public interface для копирования и возвращаем базовый объект с параметром Transform.
public interface ICopy
{
    public ICopy Copy(Transform parent);
}

// 2 Далее обновляем класс BaseEnemy, чтобы он наследовался от ICopy.
public abstract class BaseEnemy : MonoBehaviour, ICopy
{
    [SerializeField] protected int Damage;
    [SerializeField] protected string Message;
    [SerializeField] protected string Name;

    public void OnEnable()
    {
        Debug.LogFormat($"{Message} - an {Name} entered the arena.");
    }

    public virtual void Attack()
    {
        Debug.LogFormat($"{Name} attacks for {Damage} HP!");
    }

    // 3 Затем объявляем метод интерфейса Copy, который возвращает объект типа ICopy.
    public ICopy Copy(Transform parent) // Сюда попадает параметр из PrefabSpawner.cs, который передается в метод Copy() при вызове factory["Ogre"].Copy(this.transform) или factory["Knight"].Copy(this.transform). Параметр parent используется для установки родительского объекта клона, чтобы он был частью иерархии объектов в сцене.
    {
        // 4 После этого создаем переменную clone и применяем метод Instantiate для копирования и возврата базовой копии.
        BaseEnemy clone = Instantiate(this);

        // 5 Создаем переменную для хранения значения «random range» (случайный диапазон координат / область спавна) противника с помощью переменной Vector3. То есть тут случайная точка появления (координаты X и Z) на карте в пределах квадрата от -7 до 7
        var clonePosition = new Vector3(Random.Range(-7, 7), 0, Random.Range(-7, 7));

        // 6 Устанавливаем родительский объект для клона и назначаем ему локальную позицию в случайном диапазоне.
        clone.transform.SetParent(parent); // родительский объект для клона берется из названия объекта, на котором вызывается метод Copy. Например, если мы вызываем метод Copy на объекте EnemySpawner, то родительским объектом для клона будет EnemySpawner.
        clone.transform.localPosition = clonePosition;

        // 7 На последнем шаге мы возвращаем сконфигурированный объект-клон через общий тип ICopy.
        return clone;
    }
}