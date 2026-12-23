
//Добавление абстрактного фабричного класса - идеально подходит для закрытых продуктов, таких как уровень сложности или ранги предметов, не очень подходит для сценариев, в которых вам регулярно нужно добавлять новые классы продуктов, поскольку для каждого нового предмета придется создавать дочерний фабричный класс
// 1) Тут мы объявляем новый публичный абстрактный класс с именем AbstractCreator. Это второй компонент паттерна Фабричный метод — это абстрактный класс создателя, который будет использоваться для создания объектов продуктов (предметов). В нашем случае он будет использоваться для создания игровых предметов. Наша система инвентаря теперь позволяет подклассам создателя определять — какой предмет будет создан
using UnityEngine;

public abstract class AbstractCreator
{

    //1. Сперва мы добавляем поля экземпляра для игровых объектов Spawner и Model с публичными get- и защищенными set-свойствами.
    public GameObject Spawner { get; protected set; } //Свойство Spawner представляет собой пустой GameObject, который будет использоваться для организации созданных предметов в иерархии сцены. Мы используем публичное свойство с защищенным сеттером, чтобы другие классы могли получить доступ к Spawner, но не могли изменять его напрямую. Это позволяет нам контролировать создание и организацию предметов в сцене.
    public GameObject Model { get; protected set; } //Свойство Model представляет собой префаб игрового объекта, который будет использоваться для создания конкретного предмета. Мы используем публичное свойство с защищенным сеттером, чтобы другие классы могли получить доступ к Model, но не могли изменять его напрямую. Это позволяет нам контролировать создание конкретных предметов в сцене.

    // 2. Далее объявляем конструктор класса с одним аргументом, принимающим GameObject.
    public AbstractCreator(GameObject model)
    {
        // 3. Затем устанавливаем Spawner новому пустому GameObject, а Model — параметру конструктора.
        Spawner = new GameObject();
        Model = model;
    }


    // 2) Затем мы объявляем абстрактный метод Create, который будет использоваться для создания объектов продуктов (предметов). Каждый конкретный создатель будет реализовывать этот метод и создавать конкретные продукты (предметы) в соответствии с их уникальной логикой.
    public abstract IItem Create();
}

// 1 Сперва мы объявляем фабрику камешков, которая является подклассом AbstractCreator.
public class PebbleFactory : AbstractCreator
{
    //Данный код передает аргумент GameObject конструктора в каждом конкретном подклассе создателя базовому классу AbstractCreator, а затем устанавливает имя объекта Spawner. Важной частью является то, как метод Create обновляется в каждой фабрике для создания экземпляра и настройки предмета. Я жестко закодировал индивидуальные позиции каждого GameObject, чтобы они располагались перед камерой сцены, но эти значения не являются частью самого паттерна.Если вам нужна более гибкая система, вы можете передавать координаты местоположения в метод Create и таким образом управлять размещением объектов!

    // 1. Сначала мы объявляем конструктор PebbleFactory с конструктором базового класса и задаем имя объекта.
    public PebbleFactory(GameObject prefab) : base(prefab) //Передаем аргумент GameObject конструктора в каждом конкретном подклассе создателя базовому классу AbstractCreator. Это необходимо, потому что AbstractCreator требует объект GameObject в своём конструкторе:

    {
        Spawner.name = "Pebble Factory";
    }

    public override IItem Create()
    {
        // 2. После этого создаем и настраиваем объект Pebble с помощью Model и возвращаем компонент Pebble.
        var pebble = GameObject.Instantiate(Model); //В Hierarchy она появляется как Pebble(Clone)
        pebble.AddComponent<Pebble>();
        pebble.transform.position = new Vector3(-2.2f, 0.3f, -7f);
        pebble.transform.SetParent(Spawner.transform); //Устанавливаем Spawner в качестве родителя для нового объекта Pebble, чтобы он был организован в иерархии сцены. Это позволяет нам легко управлять созданными предметами и поддерживать порядок в сцене.

        return pebble.GetComponent<Pebble>();
    }
}

// 3 Затем объявляем фабрику проклятых ножей, которая является подклассом AbstractCreator
public class CursedKnifeFactory : AbstractCreator
{
    // 3. Далее объявляем конструктор CursedKnifeFactory с конструктором базового класса и задаем имя объекта.
    public CursedKnifeFactory(GameObject prefab) : base(prefab)
    {
        Spawner.name = "Cursed Knife Factory";
    }

    public override IItem Create()
    {
        // 4. Затем создаем и настраиваем объект CursedKnife, используя Model, и возвращаем компонент CursedKnife.
        var knife = GameObject.Instantiate(Model);
        knife.AddComponent<CursedKnife>();
        knife.transform.position = new Vector3(-0.6f, 0.3f, -7.6f);
        knife.transform.SetParent(Spawner.transform);

        return knife.GetComponent<CursedKnife>();
    }
}

// 5 Потом объявляем фабрику зелий, которая является подклассом AbstractCreato
public class PotionFactory : AbstractCreator
{
    // 5. Потом объявляем конструктор PotionFactory, используя конструктор базового класса, и задаем имя объекта.
    public PotionFactory(GameObject prefab) : base(prefab)
    {
        Spawner.name = "Potion Factory";
    }

    public override IItem Create()
    {
        // 6. И наконец, создаем и настраиваем объект Potion с помощью Model и возвращаем компонент Potion.
        var potion = GameObject.Instantiate(Model);
        potion.AddComponent<Potion>();
        potion.transform.position = new Vector3(0.6f, 0.3f, -7f);
        potion.transform.SetParent(Spawner.transform);

        return potion.GetComponent<Potion>(); // То есть возвращается не сам GameObject, а его компонент Potion, приведённый к интерфейсу IItem. Благодаря этому вызывающий код получает предмет и может работать с ним через общий интерфейс IItem item = factory.Create();
    }
}
