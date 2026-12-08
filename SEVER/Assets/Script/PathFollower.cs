using System.Collections.Generic;
using UnityEngine;

public class PathFollower : MonoBehaviour
{
	private AStar m_aStar;
	private GridManager m_gridManager;
	private List<PathNode> m_pathNodes;		//経路
	private Vector2 m_direction;			//現在の方向
    private Vector3 m_currentTarget;        //現在の目的地
    private Vector3Int m_previousTarget;    //前回の目的地(セル座標)
    private int m_currentIndex;				//現在のインデックス(経路のインデックス)
	private bool m_isExploring;		        //探索中かどうか
    private bool m_isSearchCompleted;       //探索完了かどうか
    private bool m_isCanceled;              //探索を中断するかどうか
    private bool m_hasPreviousTarget;       //前回の目的地が存在するか


    public bool IsSearchCompleted => m_isSearchCompleted;
	public Vector2 Dir => m_direction;

    public void Exploring(Vector3 currentPos, Vector3 goalPos)
	{
        //探索準備
        PreparationExploration(currentPos, goalPos);

        //探索中じゃないなら返す
        if (!m_isExploring) return;

        //目的地に到達したかどうかを判定
        if (Vector3.Distance(currentPos, m_currentTarget) < 0.1f)
        {
            //次の目的地に進む
            m_currentIndex++;

            //経路の最後まで到達した場合は探索終了
            if (m_currentIndex >= m_pathNodes.Count)
            {
                m_isSearchCompleted = true;
                m_isExploring = false;
                return;
            }

            //次の目的地を取得
            m_currentTarget = m_gridManager.CellToWorld(m_pathNodes[m_currentIndex].Position);

            //現在の方向を計算
            m_direction = (m_currentTarget - currentPos).normalized;
        }
    }
    
    public void CancelExploration()
    {
        m_isCanceled = true;            
        m_isExploring = false;          
        m_isSearchCompleted = false;
        m_direction = Vector2.zero;
        m_currentIndex = 0;
    }

    public void PreparationExploration(Vector3 startPos, Vector3 goalPos, bool forceRepath = false)
	{
        //オブジェクトのワールド座標をセル座標に変換
        Vector3Int goalPosition = m_gridManager.WorldToCell(goalPos);

        //前回と目的地が同じなら更新しない
        if(m_previousTarget == goalPosition && m_hasPreviousTarget && forceRepath == false && !m_isCanceled) return;

        m_isExploring = true;
        m_isSearchCompleted = false;
        m_isCanceled = false;
        m_hasPreviousTarget = true;
        m_previousTarget = goalPosition;

        //初期化
        m_direction = Vector2.zero;
        m_currentIndex = 0;

        //オブジェクトのワールド座標をセル座標に変換
        Vector3Int startPosition = m_gridManager.WorldToCell(startPos);

		//セル座標からPathNodeを取得
		PathNode startNode = m_gridManager.GetNode(startPosition);
		PathNode goalNode = m_gridManager.GetNode(goalPosition);

		//経路探索
		m_pathNodes = m_aStar.FindPath(startNode, goalNode);

        //経路が見つからなかった
        if (m_pathNodes.Count == 0)
        {
            m_isSearchCompleted = true;
            m_isExploring = false;
            return;
        }

        //最初の目的地を取得
        m_currentTarget = m_gridManager.CellToWorld(m_pathNodes[m_currentIndex].Position);

        //最初の方向を計算
        m_direction = (m_currentTarget - startPos).normalized;

        DebugPath();
	}

    public void Setting(AStar aStar, GridManager gridManager)
	{
		m_aStar = aStar;
		m_gridManager = gridManager;
	}

    private void DebugPath()
    {
		for (int i = 0; i < m_pathNodes.Count - 1; i++)
		{
			//セル座標をワールド座標に変換
			Vector3 start = m_gridManager.CellToWorld(m_pathNodes[i].Position);
			Vector3 end = m_gridManager.CellToWorld(m_pathNodes[i + 1].Position);

			Debug.DrawLine(start, end, Color.green, 20f);
		}

		Debug.Log($"探索結果：{m_pathNodes.Count}個のノード");
	}
}
