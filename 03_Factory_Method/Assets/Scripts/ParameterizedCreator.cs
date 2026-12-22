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
