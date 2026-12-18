using UnityEngine;

public class DataSpawner : MonoBehaviour
{
    void Start()
    {
        Enemy ogre = new Enemy(10, "RAWR", "Ogre", new Item("Poison dart")); // Создаем экземпляр класса Enemy с именем ogre, урон 10, сообщение "RAWR", имя "Ogre" и предмет "Poison dart". 1. Добавили предмет new Item("Poison dart") в конструктор класса Enemy.
        ogre.Print();


        // 1 	Сперва мы присваиваем результат ShallowClone новой переменной IPrototype.
        // IPrototype clonedPrototype = ogre.ShallowClone(); //ogre имеет тип Enemy. У класса Enemy уже реализован интерфейс: IPrototype, поэтому мы можем вызвать метод ShallowClone() для создания поверхностной копии объекта ogre.
        IPrototype clonedPrototype = ogre.DeepClone(); // Добавили вызов метода DeepClone() для создания глубокой копии объекта ogre. Теперь clonedPrototype содержит новый объект Enemy с отдельным экземпляром Item

        // 2 Затем пытаемся привести клонированный объект IPrototype к типу Enemy и вызвать Print
        if (clonedPrototype is Enemy clonedEnemy) // проверяет является ли объект, на который ссылается clonedPrototype, объектом типа Enemy? Если да — создать переменную clonedEnemy этого типа»
        {
            clonedEnemy.Print();

            // 1) 
            ogre.Name = "Monstrous Ogre";
            ogre.Damage = 30;

            //2. Изменяется Name предмета после клонирования противника
            ogre.Item.Name = "Potion";

            // 2)
            ogre.Print();
            clonedEnemy.Print();
        }
        // 3 Если приведение типа не удалось, выводим сообщение об ошибке в консоль.
        else
        {
            Debug.Log("Failed to clone ogre. Cloned object is not an Enemy...");
        }
    }
}