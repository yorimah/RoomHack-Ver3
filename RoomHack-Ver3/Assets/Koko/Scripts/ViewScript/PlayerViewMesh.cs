using UnityEngine;
public class PlayerViewMesh : MonoBehaviour
{
    [SerializeField, Header("視界に使用するメッシュ")]
    GameObject viewMesh;
    [SerializeField, Header("プレイヤー視界の半径")]
    private float viewRadial;
    [SerializeField]
    LayerMask targetLm;
    // 外周円弧の分割数（壁の角は ViewerGenarater 側で自動追加）
    private int segment = 96;
    //private Mesh mesh;

    ViewerGenarater viewerGenarater;
    private void Start()
    {
        MeshInit();
    }
    private void MeshInit()
    {
        viewerGenarater = new(viewMesh, this.gameObject, targetLm, segment, viewRadial);
    }
    private void LateUpdate()
    {
        viewerGenarater?.CircleViewerUpdate(Vector3.up);
    }
    private void OnDestroy()
    {
        viewerGenarater?.ViewDestroy();
        viewerGenarater = null;
    }
}