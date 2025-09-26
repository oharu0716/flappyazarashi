using UnityEngine;

public class ClearTrigger : MonoBehaviour
{
    GameObject gameController;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //げーむ開始時にGemeControllerをFindしておく
        gameController = GameObject.FindWithTag("GameController");
        Debug.Log(gameController.name);
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("ああ");
        gameController.SendMessage("IncreaseScore");
    }

}
