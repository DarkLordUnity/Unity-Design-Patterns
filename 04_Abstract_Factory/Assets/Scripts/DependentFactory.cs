using UnityEngine;
//У нас есть новые абстрактные продукты
//1. Здесь мы объявляем публичный абстрактный класс UpgradeMaterial без методов.
public abstract class UpgradeMaterial { }

//2. А затем объявляем публичный абстрактный класс Item и добавляем метод Upgrade с параметром UpgradeMaterial.
public abstract class Item
{
    public abstract void Upgrade(UpgradeMaterial material);
}

//Конкретные классы продуктов, с которыми будут работать наши фабрики

public class Iron : UpgradeMaterial { }
public class Dragonscale : UpgradeMaterial { }


//Для наших конкретных предметов мы создадим Sword и Lance, которые наследуют абстрактный класс Item и реализуют свою собственную логику улучшения. 
//3. Сначала мы объявляем новый конкретный класс Item с именем Sword и реализуем метод Upgrade.
public class Sword : Item
{
    public override void Upgrade(UpgradeMaterial material)
    {
        //4. Далее проверяем, доступен ли нужный материал UpgradeMaterial для улучшения меча Sword.
        if (material.GetType().Name == "Iron") //Каждый предмет сам определяет, какие материалы он может использовать для своего улучшения
        {
            Debug.Log("Sword upgraded => Iron Sword!");
        }
        else
        {
            Debug.Log("У вас нет подходящих материалов для улучшения.");
        }
    }
}

//5. Затем объявляем новый конкретный класс Item с именем Lance и реализуем метод Upgrade.
public class Lance : Item
{
    public override void Upgrade(UpgradeMaterial material)
    {
        //6. После этого проверяем, доступен ли нужный материал UpgradeMaterial для улучшения копья Lance.
        if (material.GetType().Name == "Dragonscale") //Каждый предмет сам определяет, какие материалы он может использовать для своего улучшения
        {
            Debug.Log("Lance upgraded => Dragonite Lance!");
        }
        else
        {
            Debug.Log("У вас нет подходящих материалов для улучшения.");
        }

    }
}

//Добавление абстрактных и конкретных фабричных классов. В нашем примере функции улучшения должны возвращать только материал и предмет. 

//7. Сперва мы объявляем новый абстрактный класс, от которого наследуют все конкретные фабрики.
public abstract class AbstractRecipeFactory
{
    //8. Затем добавляем методы абстрактной фабрики, возвращающие экземпляры каждого типа продукта.
    public abstract Item GetItem();
    public abstract UpgradeMaterial GetMaterial();
}

//9. Сначала мы объявляем новую конкретную фабрику рецепта меча, которая наследует AbstractRecipeFactory.
public class IronSwordUpgrade : AbstractRecipeFactory
{
    //10.Далее реализуем методы базового класса и возвращаем материал Iron и предмет Sword.
    public override UpgradeMaterial GetMaterial()
    {
        return new Iron();
    }

    public override Item GetItem()
    {
        return new Sword();
    }
}

//11. Затем объявляем новую конкретную фабрику рецепта копья, которая наследует AbstractRecipeFactory.
public class DragoniteLanceUpgrade : AbstractRecipeFactory
{
    //12. Наконец, реализуем методы базового класса и возвращаем материал Dragonscale и предмет Lance.
    public override UpgradeMaterial GetMaterial()
    {
        return new Dragonscale();
    }

    public override Item GetItem()
    {
        return new Lance();
    }
}