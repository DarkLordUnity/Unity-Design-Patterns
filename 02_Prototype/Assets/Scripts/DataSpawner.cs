using UnityEngine;

public class DataSpawner : MonoBehaviour
{
    void Start()
    {

        // создаем новый экземпляр factory, хранящий значения IPrototype
        Factory<IPrototype> factory = new Factory<IPrototype>();

        //1) Добавляем в фабрику
        // инициализируем и добавляем два экземпляра оригиналов enemy в фабрику
        // с помощью ключей string
        factory["Ogre"] = new Enemy(10, "RAWR", "Ogre", new Item("Poison dart"));
        factory["Knight"] = new Enemy(15, "To Arms!", "Ash Knight", new Item("Shuriken"));

        //2) Запрашиваем у фабрики экземпляры обоих базовых оригиналов врагов и выполняем их глубокое копирование
        // Запрашиваем у фабрики экземпляры обоих базовых оригиналов врагов и выполняем их глубокое копирование
        IPrototype ogrePrototype = (Enemy)factory["Ogre"].DeepClone(); // создаем глубокую копию оригинала Ogre
        IPrototype knightPrototye = (Enemy)factory["Knight"].DeepClone(); // создаем глубокую копию оригинала Knight

        // 3) Выводим в консоль свойства обоих клонированных врагов
        if (ogrePrototype is Enemy ogreEnemy)
        {
            ogreEnemy.Print();
            // Меняем свойства у оригинала внутри фабрики
            if (factory["Ogre"] is Enemy originalOgre) //factory["Ogre"] - оригинальный экземпляр Ogre
            {
                originalOgre.Name = "Monstrous Ogre";
                originalOgre.Damage = 30;
                originalOgre.Item.Name = "Potion";
                originalOgre.Print();
            }
            // Убеждаемся, что клон ogreEnemy сохранил старые значения
            ogreEnemy.Print();
        }



        if (knightPrototye is Enemy knightEnemy)
        {
            knightEnemy.Print();
        }


    }
}