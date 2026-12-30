using UnityEngine;

public class AffterImageFade : MonoBehaviour
{
    SpriteRenderer spriteRenderer;
    private float fadeColorAlpha = 0.7f;
    Color fadeColor = new Color(0, 0, 0, 0);
    // Start is called before the first frame update
    private Vector3 initPosition;
    private Quaternion initQuaternion;
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        fadeColor.a = fadeColorAlpha;
        initPosition = transform.position;
        initQuaternion = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        if (spriteRenderer == null)
        {
            Destroy(gameObject);
            return;
        }
        spriteRenderer.color -= fadeColor * GameTimer.Instance.GetScaledDeltaTime();
        if (spriteRenderer.color.a <= 0)
        {
            Destroy(gameObject);
            return;
        }
        transform.position = initPosition;
        transform.rotation = initQuaternion;
    }
}
