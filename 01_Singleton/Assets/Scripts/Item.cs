using UnityEngine;

public class Item : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            // 1 Когда игрок сталкивается с предметом, мы увеличиваем счет игрока на 1, используя SOManager.Instance.score++. Мы используем SOManager.Instance для доступа к статической переменной score в классе SOManager, которая хранит текущий счет игрока. Затем мы уничтожаем объект предмета с помощью Destroy(this.gameObject) и выводим отладочное сообщение "Item collected!" в консоль.
            SOManager.Instance.score++;

            Destroy(this.gameObject);
            Debug.Log("Item collected!");
        }
    }
}