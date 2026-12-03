using UnityEngine;

public class SpriteRandomizer : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;

    private void Awake()
    {
        if (sprites == null || sprites.Length == 0) return;

        var chosen = sprites[Random.Range(0, sprites.Length)];
        if (chosen != null)
        {
            GetComponentInChildren<SpriteRenderer>().sprite = chosen;
        }
    }
}

