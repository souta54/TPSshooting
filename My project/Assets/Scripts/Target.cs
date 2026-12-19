using UnityEngine;

public class Target : MonoBehaviour
{
    [Header("耐久力　ーー　何回撃たれたら壊れるか")]
    [SerializeField] int maxHp = 3;

    int currentHp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        currentHp = maxHp;
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        if(currentHp <= 0)
        {
            player playerScript = FindObjectOfType<player>();
            if(playerScript != null)
            {
                playerScript.AddKillCount();
            }
            gameObject.SetActive(false);
        }
    }
}
