using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class Health : MonoBehaviour
{

    [SerializeField] public float health;
    float maxHealth ;

    [SerializeField] public bool alive= true;

    public float Ratio => health / maxHealth;

    public UnityEvent Death;

    public void SetHealthPoint(float healthPoint)
    {
        health = maxHealth = healthPoint;
    }
    private void Update()
    {
        //testing

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            Damage(5);
        }

        Debug.Log($"is alive ${alive}");
    }

    void Damage(int damage)
    {
        //if (health > 0)
        //{
        //    health -= damage;
        //    health = Mathf.Max(0, health);
        //    Debug.Log("Ship Health" + health);
        //}
        //else if(health<=0)
        //{
        //    alive= false;
        //    Death?.Invoke();
        //}

        health -= damage;
        if(health<=0f && alive)
        {
            alive= false;

            Death?.Invoke();
        }
    }
}
