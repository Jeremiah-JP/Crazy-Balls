using UnityEngine;

public class SurfaceEffect : MonoBehaviour
{
    public float particleSize = 0.05f;
    public bool overrideColor = false;
    public Color customColor = Color.white;
    
    private SpriteRenderer spriteRenderer;
    
    public Color particleColor => (overrideColor || !spriteRenderer) ? customColor : spriteRenderer.color; //Picks custom color or sprite renderer color

    private void Awake()
    {
         spriteRenderer = GetComponent<SpriteRenderer>();
         if (!spriteRenderer) spriteRenderer = GetComponentInChildren<SpriteRenderer>(); //If can't find entity with spriteRenderer, try to find it in children
    }
}
