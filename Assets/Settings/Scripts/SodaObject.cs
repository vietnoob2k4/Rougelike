using UnityEngine;

public class SodaObject : CellObject
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int AmountGranted = 20;

    public override void PlayerEntered()
    {
        Destroy(gameObject);

        //increase food
        Debug.Log("Food increased");
        GameManager.Instance.ChangeFood(AmountGranted);

    }
}
