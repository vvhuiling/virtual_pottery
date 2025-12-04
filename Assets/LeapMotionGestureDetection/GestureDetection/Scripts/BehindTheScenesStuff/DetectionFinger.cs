using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Leap;

partial class DetectionManager
{
    public class DetectionFinger
    {
        Finger m_Finger;
        Finger.FingerType m_Type;

        public void SetFinger(Finger a_Finger)
        {
            m_Type = a_Finger.Type;
            m_Finger = a_Finger;
        }

        public EFinger GetFingerType()
        {
            return (EFinger)((int)m_Type);
        }

        public Quaternion GetFingerRotation()
        {
            return m_Finger.bones[0].Rotation;
        }

        public Vector3 GetFingerDirection()
        {
            return m_Finger.Direction;
        }

        public Vector3 GetTipPosition()
        {
           
            return m_Finger.TipPosition;
        }

        //Deprecated
        public Vector3 GetTipVelocity()
        {
            return new Vector3(0,0,0);
        }

        public Quaternion GetBoneRotation(ESpecificBone a_Bone)
        {
            return GetBone(a_Bone).Rotation;
        }

        public Vector3 GetBoneDirection(ESpecificBone a_Bone)
        {
            return GetBone(a_Bone).Direction;
        }

        public Vector3 GetBonePosition(ESpecificBone a_Bone)
        {
          
            return GetBone(a_Bone).Center;
        }

        Bone GetBone(ESpecificBone a_Bone)
        {
            return m_Finger.bones[(int)a_Bone];
        }

        public bool IsExtended()
        {
            return m_Finger.IsExtended;
        }

        void Start()
        {

        }

        void Update()
        {

        }
    }
}
