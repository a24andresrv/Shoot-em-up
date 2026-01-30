using TMPro;

using UnityEngine;

public class GameManager : MonoBehaviour
{
    static GameManager instance;
    const int LIVES = 3;
    const int MAX_LIVES = 4;//Vidas máximas, solo se puede conseguir una vida
    public const int POINTS_PER_ENEMY = 10; // Puntos por destruir una nave enemiga
    [SerializeField] int POINTS_PER_LIFE;
    [SerializeField] TextMeshProUGUI txtScore;
    [SerializeField] TextMeshProUGUI txtMaxScore;
    [SerializeField] TextMeshProUGUI txtMessage;
    //Array paara las imágenes que marcan las vidas 
    [SerializeField] GameObject[] imgLives;

    int score;
    int maxScore;
    //Inicializamos las vidas a la constante 
    int lives = LIVES;
    int lastExtraLifeScore = 0; // Puntuación en la que se otorgó la última vida extra


    // Método estático para obtener la instancia del GameManager
    public static GameManager GetInstance()
    {
        return instance;
    }

    // Método para agregar puntos cuando se destruye una nave enemiga
    public void AddScore(int points)
    {
        score += points;

        // Actualizar la puntuación máxima si es necesario
        if (score > maxScore)
        {
            maxScore = score;
            txtMaxScore.text = string.Format("{0,4:D4}", maxScore);
        }

        // Verificar si se debe otorgar una vida extra
        CheckExtraLife();
    }

    // Método para verificar si se debe otorgar una vida extra
    void CheckExtraLife()
    {
        // Comprobar si la puntuación actual supera el siguiente múltiplo de POINTS_PER_LIFE
        int lifeThreshold = lastExtraLifeScore + POINTS_PER_LIFE;
        
        if (score >= lifeThreshold && lives < MAX_LIVES)
        {
            lives++;
            lastExtraLifeScore = lifeThreshold;
        }
    }
    private void OnGUI()
    {
        for (int i = 0; i < imgLives.Length; i++)
        {
            imgLives[i].SetActive(i < lives);
        }
        txtScore.text = string.Format("{0,4:D4}", score);

        // Mostrar mensaje de Game Over si las vidas son 0
        if (lives == 0)
        {
            txtMessage.gameObject.SetActive(true);
        }
        else
        {
            txtMessage.gameObject.SetActive(false);
        }
    }

    // Método para perder una vida
    public void LoseLife()
    {
        if (lives > 0)
        {
            lives--;
        }
        // Las imágenes se actualizan automáticamente en OnGUI
    }

    void Update()
    {
        // Si las vidas son 0 y se pulsa espacio, reiniciar la escena
        if (lives == 0 && Input.GetKeyDown(KeyCode.Space))
        {
            lives=3;
            score=0;
        }
    }

    // Función Awake se ejecuta cuando se instancia el objeto
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject); // Evitar que el objeto se destruya al cambiar de escena
        }
        else if (instance != this)
        {
            // Si ya existe una instancia, destruimos el nuevo GameManager para mantener la singularidad
            Destroy(gameObject);
        }
    }


}