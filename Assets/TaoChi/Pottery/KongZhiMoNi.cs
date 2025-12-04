using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ¿ØÖÆÄ£ÄâÆ÷
/// </summary>
public class KongZhiMoNi : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    public Pottery pottery;
    [Space]
    public LayerMask PotteryLayerMask = 0;

    public Vector3 c;
    // Update is called once per frame
    void Update()
    {
        if (m_bResizing && DetectionManager.Get().IsBothHandsSet())
        {
            float fNewDistance = GetDistance();

            float fChange = fNewDistance - m_fLastDist;

           // m_fLastDist = fNewDistance;

            pottery.liLiang = Mathf.Abs(fChange*3);


            Vector3 pos2 = DetectionManager.Get().GetHand(EHand.eRightHand).GetFinger(EFinger.eIndex).GetTipPosition();
            Vector3 screenPos = Camera.main.WorldToScreenPoint(pos2);
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, transform.position.z));

            transform.position = new Vector3(transform.position.x, worldPos.y, transform.position.z);

            c = new Vector3(fChange*-1, 0, 0);
        }
        else
        {
            c = new Vector3(0, 0, 0);
        }

        if (Physics.Raycast(transform.position, transform.forward,out RaycastHit hit, 1000f, PotteryLayerMask))
        {
            pottery.targetWorldPos = hit.point;
            if (Input.GetKeyDown(KeyCode.Q))
            {
                c = new Vector3(1, 0, 0);
            }
            if (Input.GetKeyDown(KeyCode.W))
            {
                c = new Vector3(0, 0, 0);
            }
            pottery.ShapeIt(c);
        }


       
    }

    public float m_Scalar;

    float m_fLastDist;

    bool m_bResizing = false;


    float GetDistance()
    {
        Vector3 pos1 = DetectionManager.Get().GetHand(EHand.eLeftHand).GetFinger(EFinger.eIndex).GetTipPosition();
        Vector3 pos2 = DetectionManager.Get().GetHand(EHand.eRightHand).GetFinger(EFinger.eIndex).GetTipPosition();
        return Vector3.Distance(pos1, pos2);
    }

    public void StartResize()
    {
        m_fLastDist = GetDistance();
        m_bResizing = true;
    }

    public void EndResize()
    {
        m_bResizing = false;
    }
}
