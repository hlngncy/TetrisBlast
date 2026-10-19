using UnityEngine;
using UnityEngine.UI;

public class Block : MonoBehaviour
{
    [SerializeField] private Image image;
    public Vector3 WorldCenter
    {
        get
        {
            RectTransform rect = (RectTransform)transform;
            return rect.TransformPoint(rect.rect.center);
        }
    }
    public void Initialize(PieceType type) => image.color = PieceDefinition.GetColor(type);
}
