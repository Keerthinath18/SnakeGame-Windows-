using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class FillBoxCollider : MonoBehaviour
{
    private void Start()
    {
        FillColliderWithBlack();
    }

    void FillColliderWithBlack()
    {
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        
        GameObject fillObject = new GameObject("ColliderFill");
        fillObject.transform.SetParent(transform);
        fillObject.transform.localPosition = boxCollider.offset;
        
        SpriteRenderer spriteRenderer = fillObject.AddComponent<SpriteRenderer>();
        spriteRenderer.sprite = CreateBlackSprite();
        spriteRenderer.color = Color.black;

        // Adjusting scale to account for sprite pixels per unit
        fillObject.transform.localScale = new Vector3(boxCollider.size.x, boxCollider.size.y, 1);
        spriteRenderer.drawMode = SpriteDrawMode.Sliced;
        spriteRenderer.size = boxCollider.size;
    }

    Sprite CreateBlackSprite()
    {
        Texture2D texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        texture.SetPixels(new Color[] { Color.black, Color.black, Color.black, Color.black });
        texture.Apply();

        Rect rect = new Rect(0, 0, 2, 2);
        Vector2 pivot = new Vector2(0.5f, 0.5f);
        Sprite sprite = Sprite.Create(texture, rect, pivot, 1, 0, SpriteMeshType.FullRect);
        
        return sprite;
    }
}

