using UnityEngine;
using TMPro;
public class UISlot : MonoBehaviour
{
    public Sprite defaultSprite;
    public SpriteRenderer image;
    public TextMeshPro text;

    private void Awake()
    { 
        image = GetComponent<SpriteRenderer>();
        defaultSprite = image.sprite;
    }
}
