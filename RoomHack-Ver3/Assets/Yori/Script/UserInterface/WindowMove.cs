using UnityEngine;
using Zenject;
public class WindowMove : MonoBehaviour, ICanDrag
{
    Vector3 dragStartPos;
    public bool canDrag;

    private RectTransform rectTransform;

    //private BoxCollider2D boxCollider;

    public int Hierarchy { get; private set; }

    [Inject]
    ISetWindowList setWindoList;

    [SerializeField]
    GameObject button;

    public RectTransform target;

    Vector2 startPos;

    protected float waitSeconds = 0.01f;
    public void Awake()
    {
        if (setWindoList != null)
        {
            setWindoList.AddWindowList(this);
        }
    }

    public void ButtonSetActive(bool setActive)
    {
        button.SetActive(setActive);
    }
    private Canvas parentCanvas;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentCanvas = GetComponentInParent<Canvas>();
        //boxCollider = GetComponent<BoxCollider2D>();
        Hierarchy = (target != null ? target : transform).GetSiblingIndex();
    }
    public void ClickInit(int hierarchy)
    {
        Transform moveTarget = target != null ? target : transform;
        if (moveTarget.parent != null)
        {
            if (hierarchy < 0)
            {
                moveTarget.SetAsLastSibling();
            }
            else
            {
                moveTarget.SetSiblingIndex(Mathf.Clamp(hierarchy, 0, moveTarget.parent.childCount - 1));
            }
            Hierarchy = moveTarget.GetSiblingIndex();
        }
        if (target != null)
        {
            startPos = target.anchoredPosition;
        }
    }

    public void HierarchySet()
    {
        Hierarchy = (target != null ? target : transform).GetSiblingIndex();
    }
    void Update()
    {
        //Vector2 size = boxCollider.size;
        //size.x = rectTransform.sizeDelta.x;
        //if (boxCollider.size!=size )
        //{
        //    boxCollider.size = size;
        //}

        //// boxCollider.size = rectTransform.sizeDelta * 0.9f;
        //if (Hierarchy != transform.GetSiblingIndex())
        //{
        //    Hierarchy = transform.GetSiblingIndex();
        //}
        //if (rectTransform.sizeDelta.x <= 0 && boxCollider.enabled)
        //{
        //    boxCollider.enabled = false;
        //    button.SetActive(false);
        //}
        //if (rectTransform.sizeDelta.x >= 0 && !boxCollider.enabled)
        //{
        //    boxCollider.enabled = true;
        //}
    }
    public void DragMove(Vector3 mouseStartPos)
    {
        if (target == null)
        {
            return;
        }
        float scaleFactor = (parentCanvas != null && parentCanvas.scaleFactor > 0f) ? parentCanvas.scaleFactor : 1f;
        Vector2 delta = (Input.mousePosition - mouseStartPos) / scaleFactor;
        target.anchoredPosition = startPos + delta;
    }
    public void Exit()
    {
        if (setWindoList != null)
        {
            setWindoList.RemoveWindowList(this);
        }
        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        if (setWindoList != null)
        {
            setWindoList.RemoveWindowList(this);
        }
    }
}
