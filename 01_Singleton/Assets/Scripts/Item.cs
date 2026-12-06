using UnityEngine;

public class Item : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // 1 Когда игрок сталкивается с предметом, мы увеличиваем счет игрока на 1, используя Manager.Instance.score++. Мы используем Manager.Instance для доступа к статической переменной score в классе Manager, которая хранит текущий счет игрока. Затем мы уничтожаем объект предмета с помощью Destroy(this.gameObject) и выводим отладочное сообщение "Item collected!" в консоль.
            GenericManager.Instance.score++;

            Destroy(this.gameObject);
            Debug.Log("Item collected!");
        }
    }
}