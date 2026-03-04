using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 让两个箭头跟随双手食指位置的脚本
/// </summary>
public class HandArrowFollower : MonoBehaviour
{
    [Header("箭头对象")]
    [Tooltip("左手食指箭头")]
    public Transform leftHandArrow;
    
    [Tooltip("右手食指箭头")]
    public Transform rightHandArrow;
    
    [Header("位置偏移")]
    [Tooltip("箭头相对于指尖的偏移量")]
    public Vector3 positionOffset = Vector3.zero;
    
    [Header("平滑移动")]
    [Tooltip("是否启用平滑移动")]
    public bool useSmoothMovement = true;
    
    [Tooltip("平滑移动速度")]
    [Range(0.1f, 50f)]
    public float smoothSpeed = 10f;
    
    [Header("可见性控制")]
    [Tooltip("当手不可见时是否隐藏箭头")]
    public bool hideWhenHandNotVisible = true;
    
    private Vector3 leftArrowTargetPos;
    private Vector3 rightArrowTargetPos;
    private bool leftHandVisible = false;
    private bool rightHandVisible = false;

    void Update()
    {
        // 检查DetectionManager是否可用
        if (DetectionManager.Get() == null)
        {
            // 如果DetectionManager不可用，隐藏箭头
            if (hideWhenHandNotVisible)
            {
                SetArrowVisibility(false, false);
            }
            return;
        }

        // 更新左手箭头位置
        UpdateLeftHandArrow();
        
        // 更新右手箭头位置
        UpdateRightHandArrow();
    }

    void UpdateLeftHandArrow()
    {
        if (leftHandArrow == null) return;

        // 检查左手是否可见
        leftHandVisible = DetectionManager.Get().IsHandSet(EHand.eLeftHand);

        if (leftHandVisible)
        {
            // 获取左手食指指尖位置
            Vector3 indexTipPos = DetectionManager.Get()
                .GetHand(EHand.eLeftHand)
                .GetFinger(EFinger.eIndex)
                .GetTipPosition();

            // 计算目标位置（加上偏移）
            leftArrowTargetPos = indexTipPos + positionOffset;

            // 更新箭头位置
            if (useSmoothMovement)
            {
                // 平滑移动
                leftHandArrow.position = Vector3.Lerp(
                    leftHandArrow.position,
                    leftArrowTargetPos,
                    Time.deltaTime * smoothSpeed
                );
            }
            else
            {
                // 直接设置位置
                leftHandArrow.position = leftArrowTargetPos;
            }

            // 显示箭头
            if (hideWhenHandNotVisible)
            {
                SetArrowActive(leftHandArrow, true);
            }
        }
        else
        {
            // 隐藏箭头
            if (hideWhenHandNotVisible)
            {
                SetArrowActive(leftHandArrow, false);
            }
        }
    }

    void UpdateRightHandArrow()
    {
        if (rightHandArrow == null) return;

        // 检查右手是否可见
        rightHandVisible = DetectionManager.Get().IsHandSet(EHand.eRightHand);

        if (rightHandVisible)
        {
            // 获取右手食指指尖位置
            Vector3 indexTipPos = DetectionManager.Get()
                .GetHand(EHand.eRightHand)
                .GetFinger(EFinger.eIndex)
                .GetTipPosition();

            // 计算目标位置（加上偏移）
            rightArrowTargetPos = indexTipPos + positionOffset;

            // 更新箭头位置
            if (useSmoothMovement)
            {
                // 平滑移动
                rightHandArrow.position = Vector3.Lerp(
                    rightHandArrow.position,
                    rightArrowTargetPos,
                    Time.deltaTime * smoothSpeed
                );
            }
            else
            {
                // 直接设置位置
                rightHandArrow.position = rightArrowTargetPos;
            }

            // 显示箭头
            if (hideWhenHandNotVisible)
            {
                SetArrowActive(rightHandArrow, true);
            }
        }
        else
        {
            // 隐藏箭头
            if (hideWhenHandNotVisible)
            {
                SetArrowActive(rightHandArrow, false);
            }
        }
    }

    void SetArrowActive(Transform arrow, bool active)
    {
        if (arrow != null)
        {
            arrow.gameObject.SetActive(active);
        }
    }

    void SetArrowVisibility(bool leftVisible, bool rightVisible)
    {
        SetArrowActive(leftHandArrow, leftVisible);
        SetArrowActive(rightHandArrow, rightVisible);
    }

    /// <summary>
    /// 获取当前左手箭头目标位置
    /// </summary>
    public Vector3 GetLeftArrowTargetPosition()
    {
        return leftArrowTargetPos;
    }

    /// <summary>
    /// 获取当前右手箭头目标位置
    /// </summary>
    public Vector3 GetRightArrowTargetPosition()
    {
        return rightArrowTargetPos;
    }

    /// <summary>
    /// 检查左手是否可见
    /// </summary>
    public bool IsLeftHandVisible()
    {
        return leftHandVisible;
    }

    /// <summary>
    /// 检查右手是否可见
    /// </summary>
    public bool IsRightHandVisible()
    {
        return rightHandVisible;
    }
}

