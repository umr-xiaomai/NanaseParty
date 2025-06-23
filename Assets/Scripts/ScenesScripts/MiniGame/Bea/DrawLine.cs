/********************************************
*********** Unity2019 By 男孩无衣 ************
* 功能描述:
*********************************************/
using UnityEngine;
using UnityEngine.EventSystems;

public class DrawLine : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public LineBase curline;
    Vector3 lastPoint = Vector3.zero;
    bool isBegin = false;
    bool inArea = true;
    float thresholdTwoPoints = 0.2f;

    public enum LineType
    {
        Mesh,
        Render
    }
    public LineType lineType;

    private void Start()
    {
        switch (lineType)
        {
            case LineType.Mesh:
                curline = GameObject.FindObjectOfType<LineByMesh>();
                thresholdTwoPoints = 55;
                break;
            case LineType.Render:
                curline = GameObject.FindObjectOfType<LineByRenderer>();
                thresholdTwoPoints = 0.2f;
                break;
            default:
                break;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isBegin)
        {
            return;
        }
        curline.InitLine();
        lastPoint = Vector3.zero;
    }
    public void OnDrag(PointerEventData eventData)
    {
        if (isBegin)
        {
            return;
        }

        Vector3 point =  Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10)); ;
        if (lineType == LineType.Mesh)
        {
            point = transform.InverseTransformPoint(point);
        }
    
        if (lastPoint == Vector3.zero)
        {
            lastPoint = point;
        }
        if (curline == null )
        {
            return;
        }
        if (eventData.pointerEnter == null)
        {
            if (inArea == true)
            {
                inArea = false;
            }
        }else if (eventData.pointerEnter.name.Contains("Level"))
        {
            if (inArea == false)
            {
                if (Vector3.Distance(lastPoint, point) > thresholdTwoPoints)
                {
                    return;
                }
                else
                {
                    inArea = true;
                }
            }
            curline.AddPoint(point);
            lastPoint = point;
        }
        else
        {
            if (inArea == true)
            {
                inArea = false;
            }
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isBegin)
        {
            return;
        }
        isBegin = true;
        curline.StartGame();
        GameObject.FindObjectOfType<Canvas>().BroadcastMessage("StartGame");
    }
    private void OnDestroy()
    {
       curline = null;
    }
}

