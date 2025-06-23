/********************************************
*********** Unity2019 By 男孩无衣 ************
* 功能描述:
*********************************************/
using System.Collections.Generic;
using UnityEngine;

public class LineByRenderer : LineBase
{
    public Color lineColor; // 线条颜色
    public float lineThickness = 1; // 线条粗细
    LineRenderer line; // 线条渲染器
    Rigidbody2D rig; // 刚体
    List<Vector3> points = new List<Vector3>(); // 点的列表
    PolygonCollider2D pCollider; // 多边形碰撞体
    List<Vector2> pColliderPath = new List<Vector2>(); // 多边形碰撞体的路径

    protected override void Start()
    {
        pCollider = GetComponent<PolygonCollider2D>(); // 获取多边形碰撞体组件
        rig = GetComponent<Rigidbody2D>(); // 获取刚体组件
        line = GetComponent<LineRenderer>(); // 获取线条渲染器组件
        InitLine(); // 初始化线条
    }

    // 初始化线条
    public override void InitLine()
    {
        points.Clear(); // 清空点的列表
        line.positionCount = 0; // 线条的点数为0
        line.SetPositions(points.ToArray()); // 设置线条的点
        rig.simulated = false; // 刚体不受模拟
        GetComponent<Transform>().position = Vector3.zero; // 设置位置为(0, 0, 0)
        GetComponent<Transform>().rotation = Quaternion.identity; // 设置旋转为(0, 0, 0, 0)
        GetComponent<Rigidbody2D>().velocity = Vector3.zero; // 设置速度为(0, 0, 0)
        line.startColor = line.endColor = lineColor; // 设置线条颜色
        line.startWidth = line.endWidth = lineThickness; // 设置线条粗细
    }

    // 添加点
    public override void AddPoint(Vector3 point)
    {
        points.Add(point); // 添加点到列表
        line.positionCount = points.Count; // 线条的点数为列表中点的数量
        line.SetPositions(points.ToArray()); // 设置线条的点
    }

    // 清空点的列表
    public override void ClearPoint()
    {
        points.Clear();
    }

    // 创建碰撞体的线条
    void CreateColliderLine()
    {
        pCollider.SetPath(0, GetColliderPath(points).ToArray()); // 设置多边形碰撞体的路径
    }

    // 计算碰撞体轮廓
    List<Vector2> GetColliderPath(List<Vector3> pointList3)
    {
        // 碰撞体宽度
        float colliderWidth = line.startWidth;
        // Vector3转Vector2
        pColliderPath.Clear();
        for (int i = 0; i < pointList3.Count; i++)
        {
            pColliderPath.Add(pointList3[i]);
        }
        // 碰撞体轮廓点位
        List<Vector2> edgePointList = new List<Vector2>();
        // 以LineRenderer的点位为中心, 沿法线方向与法线反方向各偏移一定距离, 形成一个闭合且不交叉的折线
        for (int j = 1; j < pColliderPath.Count; j++)
        {
            // 当前点指向前一点的向量
            Vector2 distanceVector = pColliderPath[j - 1] - pColliderPath[j];
            // 法线向量
            Vector3 crossVector = Vector3.Cross(distanceVector, Vector3.forward);
            // 标准化, 单位向量
            Vector2 offectVector = crossVector.normalized;
            // 沿法线方向与法线反方向各偏移一定距离
            Vector2 up = pColliderPath[j - 1] + 0.5f * colliderWidth * offectVector;
            Vector2 down = pColliderPath[j - 1] - 0.5f * colliderWidth * offectVector;
            // 分别加到List的首位和末尾, 保证List中的点位可以围成一个闭合且不交叉的折线
            edgePointList.Insert(0, down);
            edgePointList.Add(up);
            // 加入最后一点
            if (j == pColliderPath.Count - 1)
            {
                up = pColliderPath[j] + 0.5f * colliderWidth * offectVector;
                down = pColliderPath[j] - 0.5f * colliderWidth * offectVector;
                edgePointList.Insert(0, down);
                edgePointList.Add(up);
            }
        }
        return edgePointList;
    }

    // 开始游戏
    public override void StartGame()
    {
        // line.Simplify(0.01f);
        CreateColliderLine(); // 创建碰撞体的线条
        rig.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // 设置碰撞检测模式为连续
        rig.simulated = true; // 刚体受模拟
    }
}

