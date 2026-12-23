// 1 Сперва мы объявляем новый публичный класс ParameterizedCreator
public class ParameterizedCreator
{
    // 2 Далее создаем публичный метод, который принимает в качестве параметра имя предмета, и возвращаем IItem
    public virtual IItem Create(string itemName)
    {
        // 3 Затем используем оператор switch для параметра имени предмета и возвращаем соответствующий экземпляр IItem.
        switch (itemName)
        {
            case "Normal":
                return new Pebble();
            case "Rare":
                return new CursedKnife();
            default:
                return null; // Возвращаем null, если имя предмета не соответствует ни одному из известных типов.
        }
    }
}

// 1 Сперва мы объявляем новый класс NoobFactory как подкласс ParameterizedCreator.
public class NoobFactory : ParameterizedCreator
{
    // 2 Далее добавляем метод Create со строковым параметром и используем оператор switch на основе itemName.
    public override IItem Create(string itemName)
    {
        // 3 Затем изменяем вариант редкого (Rare) предмета, чтобы вернуть Pebble вместо CursedKnife.
        switch (itemName)
        {
            case "Rare":
                return new Pebble();

            // 4 Потом добавляем новый вариант для предметов типа Healing, которые возвращают Pebble.
            case "Healing":
                return new Pebble();
        }

        // 5 Наконец, вызываем метод Create базового класса для обработки других вариантов.
        return base.Create(itemName); // Вызов метода Create базового класса для обработки других вариантов из класса ParameterizedCreator.
    }
}