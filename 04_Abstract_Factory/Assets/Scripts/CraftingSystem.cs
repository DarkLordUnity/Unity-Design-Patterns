using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    void Start()
    {
        // 1 Здесь мы объявляем новый экземпляр конкретного класса IronSwordUpgrade.
        var factory = new IronSwordUpgrade(); //Можем изменить фабрику IronSwordUpgrade на DragoniteLanceUpgrade для протестирования создания предметов слияния.

        // 2 Затем создаем новый экземпляр клиента и передаем фабрику в конструктор.
        var client = new Client(factory);

        // 3 После этого вызываем метод клиента для выполнения процессов фабрики.
        client.ExecuteFactoryProcesses();
    }
}
