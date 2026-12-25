using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    void Start()
    {
        // 1 Здесь мы объявляем новый экземпляр конкретного класса BlacksmithFactory.
        var factory = new BlacksmithFactory(); //Можем изменить фабрику BlacksmithFactory на FusionFactory для протестирования создания предметов слияния.

        // 2 Затем создаем новый экземпляр клиента и передаем фабрику в конструктор.
        var client = new Client(factory);

        // 3 После этого вызываем метод клиента для выполнения процессов фабрики.
        client.ExecuteFactoryProcesses();
    }
}
