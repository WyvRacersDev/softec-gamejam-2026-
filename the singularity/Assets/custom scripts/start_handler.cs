using UnityEngine;
using UnityEngine.SceneManagement;
public class StartHandler : MonoBehaviour
{
    public Material mat;

    public float strength = 0f;
    public float radius = 0f;
    public float maxStrength = 0.1f;
    public float maxRadius = 0.1f;
    public float growSpeed = 0.02f;

    public bool _growing = true;

    void Start()
    {
        // initialize from whatever the material currently has
        strength = mat.GetFloat("_Strength");
        radius = mat.GetFloat("_Radius");

        Application.targetFrameRate = 60;
    }

    void Update()
    {
        if (_growing)
        {
            strength += growSpeed * Time.deltaTime;
            radius += growSpeed * Time.deltaTime / 2;
        }
        else
        {
            strength -= growSpeed * Time.deltaTime;
            radius -= growSpeed * Time.deltaTime / 2;
        }

        strength = Mathf.Clamp(strength, 0f, maxStrength);
        radius = Mathf.Clamp(radius, 0f, maxRadius);

        mat.SetFloat("_Strength", strength);
        mat.SetFloat("_Radius", radius);
    }

    public void LoadLevel()
    {
        SceneManager.LoadScene(1);
    }

    public void Exit()
    {
        Application.Quit();
    }
}