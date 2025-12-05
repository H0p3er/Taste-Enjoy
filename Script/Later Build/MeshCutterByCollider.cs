using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshCutterByCollider : MonoBehaviour
{
    public GameObject cutPrefab; // Prefab để chứa các phần bị cắt

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.TryGetComponent<Knife>(out Knife component))
        {
            ContactPoint contact = collision.contacts[0]; // Lấy điểm va chạm đầu tiên
            Vector3 contactPoint = contact.point; // Tọa độ điểm va chạm
            Vector3 cutNormal = contact.normal; // Pháp tuyến của va chạm

            Plane cuttingPlane = new Plane(cutNormal, contactPoint); // Tạo mặt phẳng cắt

            CutMesh(cuttingPlane); // Thực hiện cắt Mesh

        }
    }


    MeshFilter currentMeshFilter;

    private void Awake()
    {
        currentMeshFilter = GetComponent<MeshFilter>();
    }

    private void CutMesh(Plane cuttingPlane)
    {
        MeshFilter meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null) return;

        Mesh mesh = meshFilter.mesh;
        Vector3[] vertices = mesh.vertices;
   

        List<Vector3> leftSide = new List<Vector3>();
        List<Vector3> rightSide = new List<Vector3>();
        List<Vector3> cutPoints = new List<Vector3>();

        // Phân loại vertices theo mặt phẳng cắt
        foreach (Vector3 vertex in vertices)
        {
            Vector3 worldPos = transform.TransformPoint(vertex);
            if (cuttingPlane.GetSide(worldPos))
                rightSide.Add(vertex);
            else
                leftSide.Add(vertex);
        }

        // Lay Index cac diem thuoc 1 tam giac
        int[] triangles = mesh.triangles;

        // Duyệt qua các tam giác trong Mesh để kiểm tra nếu có cạnh bị cắt
        for (int i = 0; i < triangles.Length; i += 3)
        {
            Vector3 v1 = transform.TransformPoint(vertices[triangles[i]]);
            Vector3 v2 = transform.TransformPoint(vertices[triangles[i + 1]]);
            Vector3 v3 = transform.TransformPoint(vertices[triangles[i + 2]]);

            bool side1 = cuttingPlane.GetSide(v1);
            bool side2 = cuttingPlane.GetSide(v2);
            bool side3 = cuttingPlane.GetSide(v3);

            if (side1 == side2 && side2 == side3)
            {
                // Nếu cả tam giác thuộc một bên       
            }
            else
            {
                // Nếu tam giác bị cắt -> Tạo điểm cắt mới
                Vector3 newPoint1 = GetCutPoint(v1, v2, cuttingPlane);
                Vector3 newPoint2 = GetCutPoint(v1, v3, cuttingPlane);
                cutPoints.Add(newPoint1);
                cutPoints.Add(newPoint2);
            }
        }

        // Tạo hai Mesh mới từ các điểm đã phân loại
        CreateMesh(leftSide, "Left Cut");
        CreateMesh(rightSide, "Right Cut");

        // Tạo mặt phẳng kết nối các điểm bị cắt
        CreateCutFace(cutPoints);
    }

    private Vector3 GetCutPoint(Vector3 A, Vector3 B, Plane plane)
    {
        float distanceA = plane.GetDistanceToPoint(A);
        float distanceB = plane.GetDistanceToPoint(B);
        float t = distanceA / (distanceA - distanceB);
        return Vector3.Lerp(A, B, t);
    }

    private void CreateMesh(List<Vector3> vertices, string name)
    {
        if (vertices.Count < 3) return;

        GameObject newObj = Instantiate(cutPrefab, transform.position, transform.rotation);
        newObj.name = name;

        Mesh newMesh = new Mesh();
        newMesh.vertices = vertices.ToArray();

        int[] newTriangles = new int[vertices.Count];
        for (int i = 0; i < vertices.Count; i++)
            newTriangles[i] = i;

        newMesh.triangles = newTriangles;
        newMesh.RecalculateNormals();
        newObj.GetComponent<MeshFilter>().mesh = newMesh;
    }

    private void CreateCutFace(List<Vector3> cutPoints)
    {
        if (cutPoints.Count < 3) return;

        GameObject cutFace = new GameObject("CutFace");
        MeshFilter mf = cutFace.AddComponent<MeshFilter>();
        MeshRenderer mr = cutFace.AddComponent<MeshRenderer>();
        Mesh mesh = new Mesh();

        mesh.vertices = cutPoints.ToArray();
        int[] triangles = new int[cutPoints.Count];
        for (int i = 0; i < cutPoints.Count; i++) triangles[i] = i;

        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mf.mesh = mesh;
    }
}
