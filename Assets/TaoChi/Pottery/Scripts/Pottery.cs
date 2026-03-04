using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Newtonsoft.Json;
using System.IO;

[RequireComponent(typeof(MeshFilter),typeof(MeshRenderer),typeof(MeshCollider))]
public class Pottery : MonoBehaviour
{
    [SerializeField]
    private Transform MainCamera = null;

    public float MinCameraZoom = 2f;
    public float MaxCameraZoom = 10f;
    public float ZoomRate = -0.1f;

    public float RotaRate = 1f;
    public float MinAngle = 0;
    public float MaxAngle = 90;

    public int InfluenceLayer = 8;
    public float TouchPower = 1.0f;

    public Material theMaterial
    {
        get { return GetComponent<Renderer>().material; }
        set
        {
            GetComponent<MeshRenderer>().material = value;
        }
    }

    [Space]
    public LayerMask PotteryLayerMask = 0;

    private Mesh theMesh = null;

    #region Serialize
    [Serializable]
    public class PotteryData
    {
        public int Details { get; set; } = 60;
        public int LayerCount { get; set; } = 30;
        public float LayerHeight { get; set; } = 0.1f;
        public float Thickness { get; set; } = 0.1f;
        public float MinRadius { get; set; }= 0.5f;
        public float MaxRadius { get; set; }= 1.5f;
        public float Scale { get; set; } = 1.0f;
        public float[] Radiuses { get; set; } = null;
    }
    public PotteryData theData = null;

    public string SaveTo( string file)
    {
        try
        {
            if (theData == null)
                throw new Exception("Nothing to Save");

            string filecontent = JsonConvert.SerializeObject(theData);
            File.WriteAllText(file, filecontent);
            IsChanged = false;
            return null;
        }
        catch(Exception e)
        {
            return e.Message;
        }
    }

    public string LoadFromFile( string path )
    {
        try
        {
            string filecontent = File.ReadAllText(path);
            theData = JsonConvert.DeserializeObject<PotteryData>(filecontent);

            CreatePottery();

            IsChanged = false;
            return null;
        }
        catch(Exception e)
        {
            return e.Message;
        }
    }

    #endregion

    #region CreateMesh
    public void CreateNew(float Radius = 1f )
    {
        theData = new PotteryData();
        theData.Radiuses = new float[theData.LayerCount + 1];
        for (int i = 0; i <= theData.LayerCount; ++i)
            theData.Radiuses[i] = Radius;

        CreatePottery();
        IsChanged = true;
    }

    public bool IsEmpty { get; private set; } = true;
    public bool IsChanged { get; private set; } = false;

    private void CreatePottery()
    {
        Init();

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();
        List<Vector2> uvs = new List<Vector2>();
        float deltaAngle = (float)(360f / (float)theData.Details) * Mathf.Deg2Rad;

        CreateBottom(deltaAngle, vertices, triangles, uvs);
        CreateOuter(deltaAngle, vertices, triangles, uvs);

        CreateTop(deltaAngle, vertices, triangles, uvs);
        CreateInner(deltaAngle, vertices, triangles, uvs);
        CreateInnerBottom(deltaAngle, vertices, triangles, uvs);

        theMesh = new Mesh();
        theMesh.name = "Pottery";
        theMesh.vertices = vertices.ToArray();
        theMesh.triangles = triangles.ToArray();
        theMesh.uv = uvs.ToArray();
        theMesh.RecalculateBounds();
        theMesh.RecalculateNormals();
        SmoothNormals();

        GetComponent<MeshFilter>().mesh = theMesh;
        GetComponent<MeshCollider>().sharedMesh = theMesh;
        
        transform.localScale = new Vector3(1f, theData.Scale, 1f);
        IsEmpty = false;
    }

    private float TouchRate = 0.0f;
    private float TouchRange = 0.0f;
    private void Init()
    {
        TouchRange = (float)InfluenceLayer * theData.LayerHeight;
        TouchRate = Mathf.PI / (TouchRange * 2f);
    }

    private void CreateBottom(float deltaAngle, List<Vector3> vertices, List<int> triangles, List<Vector2> uvs )
    {
        vertices.Add(Vector3.zero);
        uvs.Add(new Vector2(0.25f, 0.25f));

        int index = 1;

        for (int i = 0; i < theData.Details; ++i)
        {
            float angle = (float) i * deltaAngle;
            float cosAngle = Mathf.Cos(angle);
            float sinAngle = Mathf.Sin(angle);

            Vector3 v = new Vector3(theData.Radiuses[0] * cosAngle, 0, theData.Radiuses[0] * sinAngle);
            vertices.Add(v);

            triangles.Add( index );
            triangles.Add(( index >= theData.Details ) ? 1 : index + 1 );
            triangles.Add(0);

            Vector2 u = new Vector2(0.25f + 0.5f * cosAngle, 0.25f + 0.5f * sinAngle );
            uvs.Add(u);

            ++index;
        }
    }

    private void CreateOuter(float deltaAngle, List<Vector3> vertices, List<int> triangles, List<Vector2> uvs)
    {
        for( int layer = 0; layer <= theData.LayerCount; ++ layer )
        {
            float height = layer * theData.LayerHeight;
            int vIndex = vertices.Count;
            int lastIndex = vIndex - theData.Details - 1;
            int vIndexAddOne = vIndex + 1;
            int lastIndexAddOne = lastIndex + 1;

            float v = (((float)layer) / ((float)theData.LayerCount)) * 0.4f + 0.5f;

            for ( int i = 0; i <= theData.Details; ++ i )
            {
                float angle = ( i == theData.Details ) ? 0 : i * deltaAngle;
                float cosAngle = Mathf.Cos(angle);
                float sinAngle = Mathf.Sin(angle);

                Vector3 vo = new Vector3(theData.Radiuses[layer] * cosAngle, height, theData.Radiuses[layer] * sinAngle);
                vertices.Add(vo);

                if (layer > 0 && i < theData.Details )
                {
                    triangles.Add( vIndex + i );
                    triangles.Add( vIndexAddOne + i );
                    triangles.Add( lastIndex + i );

                    triangles.Add(lastIndex + i);
                    triangles.Add( vIndexAddOne + i );
                    triangles.Add(lastIndexAddOne + i );
                }

                float u = ((float) i ) / ((float)theData.Details);
                Vector2 uv = new Vector2(u, v);
                uvs.Add( uv );
            }
        }
    }

    private void CreateTop(float deltaAngle, List<Vector3> vertices, List<int> triangles, List<Vector2> uvs)
    {
        for (int h = 0; h < 2; ++h)
        {
            float inner = theData.Radiuses[theData.LayerCount -h] - theData.Thickness;
            float height = (theData.LayerCount - h) * theData.LayerHeight;

            int vIndex = vertices.Count;
            int lastIndex = vIndex - theData.Details - 1;
            int vIndexAddOne = vIndex + 1;
            int lastIndexAddOne = lastIndex + 1;

            float v = 0.95f + h * 0.05f;

            for (int i = 0; i <= theData.Details; ++i)
            {
                float angle = (i == theData.Details) ? 0 : i * deltaAngle;
                float cosAngle = Mathf.Cos(angle);
                float sinAngle = Mathf.Sin(angle);

                Vector3 vo = new Vector3(inner * cosAngle, height, inner * sinAngle);
                vertices.Add(vo);

                if (i < theData.Details)
                {
                    triangles.Add(vIndex + i);
                    triangles.Add(vIndexAddOne + i);
                    triangles.Add(lastIndex + i);

                    triangles.Add(lastIndex + i);
                    triangles.Add(vIndexAddOne + i);
                    triangles.Add(lastIndexAddOne + i);
                }

                float u = ((float)i) / ((float)theData.Details);
                Vector2 uv = new Vector2(u, v);
                uvs.Add(uv);
            }
        }
    }

    private void CreateInner(float deltaAngle, List<Vector3> vertices, List<int> triangles, List<Vector2> uvs)
    {
        int count = theData.LayerCount - 1;
        for (int layer = 1; layer < count; ++layer)
        {
            int idx = count - layer;
            float inner = theData.Radiuses[idx] - theData.Thickness;
            float height = ((float)idx) * theData.LayerHeight;
            int vIndex = vertices.Count;
            int lastIndex = vIndex - theData.Details - 1;
            int vIndexAddOne = vIndex + 1;
            int lastIndexAddOne = lastIndex + 1;

            float v = 0.5f - ((((float)layer) / ((float)count )) * 0.5f );

            for (int i = 0; i <= theData.Details; ++i)
            {
                float angle = (i == theData.Details) ? 0 : i * deltaAngle;
                float cosAngle = Mathf.Cos(angle);
                float sinAngle = Mathf.Sin(angle);

                Vector3 vo = new Vector3(inner * cosAngle, height, inner * sinAngle);
                vertices.Add(vo);

                if ( i < theData.Details)
                {
                    triangles.Add(vIndex + i);
                    triangles.Add(vIndexAddOne + i);
                    triangles.Add(lastIndex + i);

                    triangles.Add(lastIndex + i);
                    triangles.Add(vIndexAddOne + i);
                    triangles.Add(lastIndexAddOne + i);
                }

                float u = ((float)i) / ((float)theData.Details) * 0.5f + 0.5f;
                Vector2 uv = new Vector2(u, v);
                uvs.Add(uv);
            }
        }
    }

    private void CreateInnerBottom(float deltaAngle, List<Vector3> vertices, List<int> triangles, List<Vector2> uvs)
    {
        int index = vertices.Count;
        float inner = theData.Radiuses[0] - theData.Thickness;

        for (int i = 0; i < theData.Details; ++i)
        {
            float angle = (float)i * deltaAngle;
            float cosAngle = Mathf.Cos(angle);
            float sinAngle = Mathf.Sin(angle);

            Vector3 v = new Vector3(inner * cosAngle, theData.LayerHeight, inner * sinAngle);
            vertices.Add(v);

            triangles.Add(index + theData.Details);
            triangles.Add((i >= theData.Details - 1) ? index : index + i + 1 );
            triangles.Add(index + i);

            Vector2 u = new Vector2(0.75f + 0.5f * cosAngle, 0.25f + 0.5f * sinAngle);
            uvs.Add(u);
        }

        vertices.Add(new Vector3(0, theData.LayerHeight, 0));
        uvs.Add(new Vector2(0.75f, 0.25f));
    }

    private void SmoothNormals()
    {
        Vector3[] normals = theMesh.normals;

        int step = theData.Details + 1;
        int start = step;
        int end = (theData.LayerCount + 1) * 2 * step;

        for (int i = start; i <= end; i += step)
        {
            int index1 = i;
            int index2 = i + theData.Details;

            Vector3 normal = ((normals[index1] + normals[index2]) / 2f).normalized;
            normals[index1] = normal;
            normals[index2] = normal;
        }

        theMesh.normals = normals;
    }

    #endregion

    #region Operation
    public enum PotteryOperation
    {
        Shaping,
        Smoothing,
        Camera
    }

    public PotteryOperation theOperator = PotteryOperation.Camera;

    private void CameraController()
    {
        float w = 0;
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);

            if (((touch1.phase == TouchPhase.Moved) || (touch1.phase == TouchPhase.Stationary)) &&
                ((touch2.phase == TouchPhase.Moved) || (touch2.phase == TouchPhase.Stationary)))
            {
                Vector3 oldpos1 = touch1.position - touch1.deltaPosition;
                Vector3 oldpos2 = touch2.position - touch2.deltaPosition;
                float oldDis = (oldpos2 - oldpos1).magnitude;
                float nowDis = (touch2.position - touch1.position).magnitude;
                w = oldDis - nowDis;
            }
        }
        else if( Input.touchCount == 1 )
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                Vector3 euler = MainCamera.eulerAngles;
                float yAngle = touch.deltaPosition.x * RotaRate + euler.y;
                float xAngle = ClampAngle(touch.deltaPosition.y * RotaRate + euler.x, MinAngle, MaxAngle);

                MainCamera.rotation = Quaternion.Euler(xAngle, yAngle, 0);
            }
        }
        else
        {
            w = -Input.GetAxis("Mouse ScrollWheel");
            if (Input.GetMouseButton(0))
            {
                float x = Input.GetAxis("Mouse X") * RotaRate;
                float y = -Input.GetAxis("Mouse Y") * RotaRate;

                Vector3 euler = MainCamera.eulerAngles;

                float yAngle = x + euler.y;
                float xAngle = ClampAngle(y + euler.x, MinAngle, MaxAngle);

                MainCamera.rotation = Quaternion.Euler(xAngle, yAngle, 0);
            }
        }

        Vector3 offset = MainCamera.position - transform.position;
        Vector3 distance = Vector3.zero;
        distance.z = -Mathf.Clamp(offset.magnitude + w * ZoomRate, MinCameraZoom, MaxCameraZoom);
        MainCamera.position = MainCamera.rotation * distance + transform.position;
    }

    private float ClampAngle(float angle, float min, float max)
    {
        if (angle > 180)
            angle -= 360;

        return Mathf.Clamp(angle, min, max);
    }
    /// <summary>
    /// ����
    /// </summary>
    private void ShapingOper()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Began)
            {
                if (Physics.Raycast(Camera.main.ScreenPointToRay(touch.position), out RaycastHit hit, 1000f, PotteryLayerMask))
                {
                    targetWorldPos = hit.point;
                    isShaping = true;
                }
                else
                    isShaping = false;
            }
            else if (isShaping && (touch.phase == TouchPhase.Moved))
            {
                ShapeIt(touch.deltaPosition);
            }
            else if (touch.phase == TouchPhase.Ended)
                isShaping = false;
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                lastScreenPos = Input.mousePosition;
                if (Physics.Raycast(Camera.main.ScreenPointToRay(lastScreenPos), out RaycastHit hit, 1000f, PotteryLayerMask))
                {
                    targetWorldPos = hit.point;
                    isShaping = true;
                }
                else
                    isShaping = false;
            }
            else if (isShaping && Input.GetMouseButton(0))
            {
                Vector3 currPos = Input.mousePosition;
                ShapeIt(currPos - lastScreenPos);
                lastScreenPos = currPos;
            }
            else if (Input.GetMouseButtonUp(0))
                isShaping = false;
        }
    }

    private bool IsInRight()
    {
        Vector3 target = MainCamera.InverseTransformPoint(targetWorldPos);
        Vector3 pottery = MainCamera.InverseTransformPoint(transform.position);

        return target.x > pottery.x;
    }
    public float liLiang;
    public void ShapeIt( Vector3 deltaPos )
    {
        bool bHorizontal = false;
        bool bVertical = false;

        float dirRate = 0, scale = 0;
        if (deltaPos.x > 0.01f)
        {
            dirRate = IsInRight() ? 1f : -1f;
            bHorizontal = true;
        }
        else if (deltaPos.x < -0.01f)
        {
            dirRate = IsInRight() ? -1f : 1f;
            bHorizontal = true;
        }

        if (deltaPos.y > 0.02f)
        {
            scale = 0.001f;
            bVertical = true;
        }
        else if( deltaPos.y < -0.02f)
        {
            scale = -0.001f;
            bVertical = true;
        }

        if (bHorizontal)
        {
            Vector3 targetPos = transform.InverseTransformPoint(targetWorldPos);
            Vector3[] vertices = theMesh.vertices;
            for (int i = 0; i <= theData.LayerCount; ++i)
            {
                float layerHeight = (float)i * theData.LayerHeight;
                float dis = Mathf.Abs(targetPos.y - layerHeight);

                if( dis < TouchRange )
                {
                    SetLayerRadius( vertices, i, liLiang*dirRate * Mathf.Cos( dis * TouchRate ) * TouchPower * Time.deltaTime * 3f );
                }
            }

            theMesh.vertices = vertices;
            theMesh.RecalculateBounds();
            theMesh.RecalculateNormals();
            SmoothNormals();
        }

        if( bVertical)
        {
            Vector3 sc = transform.localScale;
            sc.y = Mathf.Clamp(sc.y + scale, 0.5f, 1.5f);
            theData.Scale = sc.y;
            transform.localScale = sc;
        }

        if( !IsChanged )
            IsChanged = bHorizontal || bVertical;
    }

    private void SetLayerRadius( Vector3 [] vertices, int layer, float power )
    {
        theData.Radiuses[layer] = Mathf.Clamp(theData.Radiuses[layer] + power, theData.MinRadius, theData.MaxRadius);

        if ( layer == 0 )
        {
            int end = theData.Details * 2 + 1;
            for( int i = 1; i <= end; ++ i )
            {
                Vector3 dir = vertices[i];
                dir.y = 0;

                vertices[i].x = 0;
                vertices[i].z = 0;
                vertices[i] += dir.normalized * theData.Radiuses[layer];
            }
        }
        else
        {
            int step = theData.Details + 1;
            int start = step * ( layer + 1 );
            int end = start + step;
            for( int i = start; i < end; ++ i )
            {
                Vector3 dir = vertices[i];
                dir.y = 0;
                
                vertices[i].x = 0;
                vertices[i].z = 0;
                vertices[i] += dir.normalized * theData.Radiuses[layer];
            }

            start = ((theData.LayerCount * 2 + 1) - layer + 1) * step;
            end = start + step;
            for (int i = start; i < end; ++i)
            {
                Vector3 dir = vertices[i];
                dir.y = 0;

                vertices[i].x = 0;
                vertices[i].z = 0;
                vertices[i] += dir.normalized * (theData.Radiuses[layer] - theData.Thickness);
            }

            if (layer == 1)
            {
                start = vertices.Length - step;
                end = start + theData.Details;
                for (int i = start; i < end; ++i)
                {
                    Vector3 dir = vertices[i];
                    dir.y = 0;

                    vertices[i].x = 0;
                    vertices[i].z = 0;
                    vertices[i] += dir.normalized * (theData.Radiuses[layer] - theData.Thickness);
                }
            }
        }
    }

    private void SmoothOper()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Moved )
            {
                if (Physics.Raycast(Camera.main.ScreenPointToRay(touch.position), out RaycastHit hit, 1000f, PotteryLayerMask))
                {
                    targetWorldPos = hit.point;
                    SmoothIt();
                }
            }
        }
        else
        {
            if(Input.GetMouseButton(0))
            {
                if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hit, 1000f, PotteryLayerMask))
                {
                    targetWorldPos = hit.point;
                    SmoothIt();
                }
            }
        }
    }

    private struct smoothNode
    {
        public int layer;
        public float power;
    };

    List<smoothNode> smoothLayers = new List<smoothNode>();
    private void SmoothIt()
    {
        Vector3 targetPos = transform.InverseTransformPoint(targetWorldPos);
        smoothLayers.Clear();

        for (int i = 0; i <= theData.LayerCount; ++i)
        {
            float layerHeight = (float)i * theData.LayerHeight;
            float dis = Mathf.Abs(targetPos.y - layerHeight);

            if (dis < TouchRange )
            {
                smoothLayers.Add(new smoothNode
                {
                    layer = i,
                    power = ( 1 - dis / TouchRange ) * TouchPower * Time.deltaTime
                    //power = (dis * TouchRate) * TouchPower * Time.deltaTime
                });
            }
        }

        if (smoothLayers.Count > 0)
        {
            Vector3[] vertices = theMesh.vertices;
            
            float averRaduis = 0;
            foreach (var node in smoothLayers)
            {
                averRaduis += theData.Radiuses[node.layer];
            }
            averRaduis /= (float)smoothLayers.Count;

            foreach( var node in smoothLayers)
            {
                SetLayerRadius(vertices, node.layer, ( averRaduis - theData.Radiuses[node.layer] ) * node.power );
            }

            theMesh.vertices = vertices;
            theMesh.RecalculateBounds();
            theMesh.RecalculateNormals();
            SmoothNormals();
        }
    }

    #endregion

    private void Awake()
    {
        if (MainCamera == null)
            MainCamera = Camera.main.transform;
    }

    public Vector3 targetWorldPos = Vector3.zero;
    public bool isShaping = false;
    private Vector3 lastScreenPos = Vector3.zero;

    public void Start()
    {
        CreateNew();
    }

    private void Update()
    {
        switch (theOperator)
        {
            case PotteryOperation.Camera:
                CameraController();
                break;

            case PotteryOperation.Shaping:
                ShapingOper();
                break;

            case PotteryOperation.Smoothing:
                SmoothOper();
                break;
        }

        //ShowNormals();
    }

    /*
    private void ShowNormals()
    {
        if (IsEmpty)
            return;

        Vector3[] positions = theMesh.vertices;
        Vector3 [] normals = theMesh.normals;

        for( int i = 0; i < normals.Length; ++i )
        {
            Vector3 dir = transform.TransformDirection(normals[i]);
            Vector3 pos = transform.TransformPoint(positions[i]);

            Debug.DrawLine(pos, pos+dir.normalized *0.2f, Color.red);
        }
    }
    //*/
}
