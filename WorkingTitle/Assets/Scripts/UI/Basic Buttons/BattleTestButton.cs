using UnityEngine;

public class BattleTestButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void battleClicked()
    {
        GameManager.Instance.testBattle();
    }
}
