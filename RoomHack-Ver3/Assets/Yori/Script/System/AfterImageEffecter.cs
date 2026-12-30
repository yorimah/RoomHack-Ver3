using UnityEngine;

public class AfterImageEffecter : MonoBehaviour
{
    private SpriteRenderer sourceSpriteRenderer;
    private SpriteRenderer affterImageSpriteRender;
    private Color initColor;
    private float timer = 0;
    private float generateEffectTime = 0.2f;
    private GameObject affterImageObject;

    void Start()
    {
        sourceSpriteRenderer = this.GetComponent<SpriteRenderer>();
        if (sourceSpriteRenderer != null)
        {
            initColor = sourceSpriteRenderer.color;
            initColor.a = 0.5f;
        }
    }

    void Update()
    {
        if (GameTimer.Instance != null && GameTimer.Instance.IsHackTime)
        {
            if (timer >= generateEffectTime)
            {
                GenerateAffterImage();
            }
            else
            {
                timer += GameTimer.Instance.GetScaledDeltaTime();
            }
        }
    }

    void GenerateAffterImage()
    {
        if (sourceSpriteRenderer == null)
        {
            return;
        }
        affterImageObject = new GameObject(gameObject.name + "AfferImage");
        affterImageObject.transform.parent = this.transform;
        affterImageObject.transform.position = this.transform.position;
        affterImageObject.transform.rotation = this.transform.rotation;
        affterImageObject.transform.localScale = new Vector3(1, 1, 1);
        affterImageSpriteRender = affterImageObject.AddComponent<SpriteRenderer>();
        affterImageObject.AddComponent<AffterImageFade>();
        affterImageSpriteRender.sprite = sourceSpriteRenderer.sprite;
        affterImageSpriteRender.color = initColor;
        timer = 0;
    }
}
