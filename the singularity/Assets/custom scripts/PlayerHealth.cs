using StarterAssets;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class PlayerHealth : MonoBehaviour
{
    public float MaxHealth = 100f;
    private float _currentHealth;

    Vector3 Spawn;
    void Start()
    {
        _currentHealth = MaxHealth;
        Spawn = transform.position;
        //Spawn.y += 5; 
    }

    public void TakeDamage(float amount)
    {
        _currentHealth -= amount;
        Debug.Log($"Player health: {_currentHealth}");

        if (_currentHealth <= 0f) 
            Die();
    }

    public void Die()
    {
        Debug.Log("Player died");

        CharacterController cc = GetComponent<CharacterController>(); //manhoos hi nikla ye at the end of teh day

        FirstPersonController fpcc = GetComponent<FirstPersonController>();
           
        cc.enabled = false;
        transform.position = Spawn;
        fpcc.ResetEnvironment();
        cc.enabled = true;

        _currentHealth = MaxHealth;

    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("portals")) return;

        Die();
    }

    [SerializeField] int SceneIndex;

    private void OnTriggerEnter(Collider collision)
    {
        if(collision.gameObject.CompareTag("level clear cube"))
        {
            SceneManager.LoadScene(SceneIndex);
        }
        //else
        //{
        //    Debug.Log(collision.gameObject.tag);
        //}
    }


}