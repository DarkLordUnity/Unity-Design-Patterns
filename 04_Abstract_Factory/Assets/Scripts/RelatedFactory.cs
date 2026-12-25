//Здесь объявлен публичный интерфейс public interface, который должен реализовывать все продукты кузницы. Он добавляет два метода интерфейса для создания и разборки предметов.
using UnityEngine; //Для Debug.Log

public interface IForge //Кузница
{
    void Craft();
    void Disassemble();
}

//Далее мы объявляем публичный интерфейс public interface для продуктов торговой лавки. Затем добавляем два метода интерфейса для покупки и продажи предметов.
public interface IMerchant //Торговец
{
    void Buy();
    void Sell();
}

//1 Мы объявляем новый конкретный класс для кузницы и реализуем интерфейс IForge. Разделение кузницы на Кузница кузнеца и Кузница слияния
public class BlacksmithForge : IForge //Кузница кузнеца
{
    //2 Далее определяем методы интерфейса IForge, сопровождаемые сообщениями в консоли, для создания и разборки обычных предметов.
    public void Craft()
    {
        Debug.Log("Ваше изделие было создано из сырьевых материалов!");
    }
    public void Disassemble()
    {
        Debug.Log("Изделие было разобрано на свои сырьевые материалы.");
    }
}

//3 Затем объявляем новый конкретный класс для кузницы-плавильни и реализуем интерфейс IForge.
public class FusionForge : IForge //Кузница слияния
{
    //4 Далее определяем методы интерфейса IForge, сопровождаемые сообщениями в консоли, для создания и разборки редких предметов слияния.
    public void Craft()
    {
        Debug.Log("Ваши предметы были соединены вместе!");
    }

    public void Disassemble()
    {
        Debug.Log("Соединенный предмет был возвращен к редким материалам.");
    }
}

//5 Объявляем новый конкретный класс для торговца-кузнеца, использующий интерфейс IMerchant. Разделение торговца на Торговец кузнеца и Торговец слияния
public class BlacksmithMerchant : IMerchant //Торговец кузнеца
{
    //6 Определяем методы интерфейса IMerchant для покупки и продажи обычных предметов с выводом сообщений в консоль.
    public void Buy()
    {
        Debug.Log("Спасибо, что расплатились золотом!");
    }

    public void Sell()
    {
        Debug.Log("Вы бы приняли золото за этот предмет?");
    }
}

//7 Объявляем новый конкретный класс для торговца-плавильщика, использующий интерфейс IMerchant.
public class FusionMerchant : IMerchant //Торговец слияния
{
    //8 Определяем методы интерфейса IMerchant для покупки и продажи предметов слияния с выводом сообщений в консоль.
    public void Buy()
    {
        Debug.Log("Мы принимаем только души для слияний.");
    }

    public void Sell()
    {
        Debug.Log("Мы можем заплатить вам только душами.");
    }
}

//9 Объявляем новый публичный интерфейс IAbstractFactory, который должны реализовывать все конкретные фабрики.
public interface IAbstractFactory
{
    //10 Добавляем два метода интерфейса для создания систем кузницы и торговой лавки, которые будут реализованы в конкретных фабриках. Для возврата экземпляра каждого абстрактного продукта.
    IForge CreateForgeSystem();
    IMerchant CreateMerchantSystem();
}

//11 В этой строке мы объявляем новую конкретную фабрику BlacksmithFactory для системы создания обычных предметов.
public class BlacksmithFactory : IAbstractFactory
{
    //12 Далее реализуем фабричный метод CreateForgeSystem и возвращаем новый экземпляр BlacksmithForge. Совмещение кузницы и торговца на Кузница кузнеца и Торговец кузнеца
    public IForge CreateForgeSystem()
    {
        return new BlacksmithForge(); //Кузница кузнеца
    }
    //13 Затем реализуем фабричный метод CreateMerchantSystem и возвращаем экземпляр BlacksmithMerchant.
    public IMerchant CreateMerchantSystem()
    {
        return new BlacksmithMerchant(); //Торговец кузнеца
    }
}

//14 После этого объявляем новую конкретную фабрику FusionFactory для системы слияния предметов. Совмещение кузницы и торговца на Кузница слияния и Торговец слияния
public class FusionFactory : IAbstractFactory
{
    //15 Далее реализуем фабричный метод CreateForgeSystem и возвращаем новый экземпляр FusionForge.
    public IForge CreateForgeSystem()
    {
        return new FusionForge(); //Кузница слияния
    }
    //16 Затем реализуем фабричный метод CreateMerchantSystem и возвращаем экземпляр FusionMerchant.
    public IMerchant CreateMerchantSystem()
    {
        return new FusionMerchant(); //Торговец слияния
    }
}