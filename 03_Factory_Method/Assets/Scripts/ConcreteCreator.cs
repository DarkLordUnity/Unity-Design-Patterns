using System.Collections.Generic;
using UnityEngine;

//Этот код добавляет три фабричных метода для возврата обычных, редких и исцеляющих предметов с реализациями по умолчанию, а также метод CreateInventory для формирования списка инвентаря. Обратите внимание, что каждый фабричный метод, возвращающий предмет, помечен как virtual. Это позволяет переопределять любой из них (или все сразу) в подклассе. Преимущество такого подхода заключается в том, что нам не нужно постоянно создавать конкретные фабричные классы для каждого типа предметов, которые мы захотим добавить (использование параллельных иерархий усложнило бы расширение игры, особенно с загружаемым контентом в виде DLC).
// 1.	Сперва мы создаем публичный класс ConcreteCreator
public class ConcreteCreator
{


    // 1) Первым делом мы объявляем новое поле экземпляра для игрового объекта Spawner.
    public GameObject Spawner { get; protected set; }

    // 2) Далее добавляем три новых поля экземпляра для каждого предмета модели GameObject.
    public GameObject PebbleModel { get; protected set; }
    public GameObject KnifeModel { get; protected set; }
    public GameObject PotionModel { get; protected set; }

    // 3) Затем добавляем защищенный список предметов, инициализируем его пустым списком и добавляем переменную с открытым доступом.
    protected List<IItem> _items = new List<IItem>();
    public List<IItem> Items
    {
        get { return _items; } //Возвращаем список предметов, который мы создали в предыдущем блоке кода.
    }

    // 4) После этого объявляем конструктор класса, создаем экземпляр объекта Spawner и изменяем его имя
    public ConcreteCreator()
    {
        Spawner = new GameObject();
        Spawner.name = "Concrete Factory";

        // 5) Потом используем класс Resources для загрузки каждой модели предмета по имени и приведения каждого из них к GameObject.
        PebbleModel = Resources.Load("Pebble") as GameObject;
        KnifeModel = Resources.Load("Knife") as GameObject;
        PotionModel = Resources.Load("Potion") as GameObject;

        // 6) Наконец, вызываем CreateInventory для инициализации предметов по умолчанию.
        CreateInventory();
    }

    public virtual IItem NormalItem()
    {
        // 7) Сначала мы создаем и настраиваем объект Pebble с помощью Model, а затем возвращаем компонент Pebble.
        var pebble = GameObject.Instantiate(PebbleModel);
        var item = pebble.AddComponent<Pebble>();

        pebble.transform.position = new Vector3(-2.2f, 0.3f, -7f);
        pebble.transform.SetParent(Spawner.transform);
        _items.Add(item); //Добавляем предмет в список предметов, который мы создали ранее.

        return pebble.GetComponent<Pebble>();
    }

    public virtual IItem RareItem()
    {
        // 8) Далее создаем и настраиваем объект CursedKnife, используя Model, и возвращаем компонент CursedKnife.
        var knife = GameObject.Instantiate(KnifeModel);
        var item = knife.AddComponent<CursedKnife>();

        knife.transform.position = new Vector3(-0.6f, 0.3f, -7.6f);
        knife.transform.SetParent(Spawner.transform);
        _items.Add(item);

        return knife.GetComponent<CursedKnife>();
    }

    public virtual IItem HealingItem()
    {
        // 9) Наконец, создаем и настраиваем объект Potion через Model, после чего возвращаем компонент Potion.
        var potion = GameObject.Instantiate(PotionModel);
        var item = potion.AddComponent<Potion>();

        potion.transform.position = new Vector3(0.6f, 0.3f, -7f);
        potion.transform.SetParent(Spawner.transform);
        _items.Add(item);

        return potion.GetComponent<Potion>();
    }


    // 2.	Наконец, добавляем публичный метод, возвращающий предварительно сформированный список предметов инвентаря, и возвращаем один предмет каждого типа.
    public List<IItem> CreateInventory()
    {
        return new List<IItem>()
        {
            NormalItem(),
            RareItem(),
            HealingItem(),
        };
    }

}