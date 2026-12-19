using UnityEngine;
// 1 Первым делом мы объявляем новый класс MonoBehaviour.
public class Clone : MonoBehaviour
{
    // 2 Далее добавляем обобщенный метод для копирования и возврата клонированного объекта типа T, где T — компонент Component.
    public T Copy<T>() where T : Component //Метод должен вернуть не сам Clone, а компонент того типа, который указал вызывающий код. 
    {
        // 3 Затем создаем переменную объекта clone и применяем метод Instantiate, чтобы скопировать и вернуть базовую копию.
        Clone instance = Instantiate(this);

        // 4 Создаем переменную spawner и с помощью GameObject.Find назначаем объект Enemy Spawner по имени.
        GameObject spawner = GameObject.Find("Enemy Spawner");
        var enemyRange = new Vector3(Random.Range(-7, 7), 0, Random.Range(-7, 7)); //Создаем переменную для хранения случайного диапазона позиций врагов с помощью переменной Vector3.

        // 5 После этого устанавливаем родителя клона и локальную позицию клона в соответствии с вектором случайного диапазона.
        instance.transform.SetParent(spawner.transform);
        instance.transform.localPosition = enemyRange;

        // 6 Возвращаем компонент типа T из клонированного экземпляра.
        return instance.GetComponent<T>();
    }
}
