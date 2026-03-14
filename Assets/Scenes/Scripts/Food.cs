using UnityEngine;
using System.Collections;

[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class Food : MonoBehaviour
{
    public Collider2D gridArea;
    [SerializeField] private Color normalColor = Color.red;
[SerializeField] private Color powerupColor = Color.blue;
[SerializeField] private float powerupDuration = 5f;
[SerializeField] private float powerupSpeedMultiplier = 2f;
[SerializeField] private int redApplesBeforeBlue = 6;
[SerializeField] [Range(0f, 1f)] private float blueAppleChance = 0.2f;
[SerializeField] private float powerupBlinkDuration = 2f;
[SerializeField] private float blinkInterval = 0.15f;[SerializeField] private AudioClip redAppleSound;
[SerializeField] private AudioClip blueAppleSound;

private AudioSource source;
private SpriteRenderer spriteRenderer;
private bool isPowerupApple = false;
private int redApplesEaten = 0;
private Coroutine powerupCoroutine;

    private Snake snake;

    private void Awake()
    {
      snake = FindObjectOfType<Snake>();
      spriteRenderer = GetComponent<SpriteRenderer>();
      source = GetComponent<AudioSource>();
    }

    private void Start()
    {
         SetFoodType(false);
         RandomizePosition();
    }

    public void RandomizePosition()
    {
        Bounds bounds = gridArea.bounds;

        // Pick a random position inside the bounds
        // Round the values to ensure it aligns with the grid
        int x = Mathf.RoundToInt(Random.Range(bounds.min.x, bounds.max.x));
        int y = Mathf.RoundToInt(Random.Range(bounds.min.y, bounds.max.y));

        // Prevent the food from spawning on the snake
        while (snake.Occupies(x, y))
        {
            x++;

            if (x > bounds.max.x)
            {
                x = Mathf.RoundToInt(bounds.min.x);
                y++;

                if (y > bounds.max.y) {
                    y = Mathf.RoundToInt(bounds.min.y);
                }
            }
        }

        transform.position = new Vector2(x, y);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
    Snake hitSnake = other.GetComponent<Snake>();

    if (hitSnake == null)
    {
        return;
    }

    hitSnake.Grow();
    GameBehavior.Instance.AddScore(10);

    if (isPowerupApple)
    {
         source.PlayOneShot(blueAppleSound);

        if (powerupCoroutine != null)
        {
            StopCoroutine(powerupCoroutine);
        }

        powerupCoroutine = StartCoroutine(ApplyPowerup(hitSnake));
    }
    else
    {
        source.PlayOneShot(redAppleSound);
        redApplesEaten++;
    }

          ChooseNextFoodType();
         RandomizePosition();
    }


    private void ChooseNextFoodType()
{
    if (redApplesEaten < redApplesBeforeBlue)
    {
        SetFoodType(false);
    }
    else
    {
        bool shouldBeBlue = Random.value < blueAppleChance;
        SetFoodType(shouldBeBlue);
    }
}

private void SetFoodType(bool makePowerup)
{
    isPowerupApple = makePowerup;

    if (spriteRenderer != null)
    {
        spriteRenderer.color = isPowerupApple ? powerupColor : normalColor;
    }
}

private IEnumerator ApplyPowerup(Snake hitSnake)
{
    
    hitSnake.speedMultiplier = powerupSpeedMultiplier;
    hitSnake.moveThroughWalls = true;
    hitSnake.SetHeadPowerupVisual(true);
    hitSnake.SetHeadVisible(true);

    float steadyTime = powerupDuration - powerupBlinkDuration;
    if (steadyTime > 0f)
    {
        yield return new WaitForSeconds(steadyTime);
    }

    float blinkTime = 0f;
    bool visible = false;

    while (blinkTime < powerupBlinkDuration)
    {
        visible = !visible;
        hitSnake.SetHeadVisible(visible);

        yield return new WaitForSeconds(blinkInterval);
        blinkTime += blinkInterval;
    }

    hitSnake.SetHeadVisible(true);
    hitSnake.SetHeadPowerupVisual(false);
    hitSnake.speedMultiplier = 1f;
    hitSnake.moveThroughWalls = false;

    powerupCoroutine = null;
}
}    