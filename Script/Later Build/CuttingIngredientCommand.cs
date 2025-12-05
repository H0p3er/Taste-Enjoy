using System.Collections.Generic;
using UnityEngine;

public class CuttingIngredientCommand
{
    public void Execute(IInteractable actor, IInteractable target)
    {
        Debug.Log(this + " is Cutting" + target);
        MeshCut meshCut = new MeshCut();
        meshCut.Cut(actor as Knife, target as Ingredient);
    }


}


public class MeshCut
{
  
    /// <summary>
    /// 
    /// </summary>
    /// <param name="knife"></param>
    /// <param name="ingredient"></param>
    public void Cut(Knife knife ,Ingredient ingredient)
    {
        MeshFilter knifeMesh = knife.gameObject.GetComponent<MeshFilter>();

        MeshFilter ingremeshFilter = ingredient.gameObject.GetComponent<MeshFilter>();
        
        Transform transform = ingredient.gameObject.GetComponent<Transform>();

        if (knifeMesh == null) return;
        Mesh mesh = knifeMesh.mesh;
        Vector3[] vertices = mesh.vertices;
        int[] triangles = mesh.triangles;
        foreach (Vector3 vector3 in vertices)
        {
         /*   Debug.Log("Vertices" + vector3);*/
        }

       
        

        List<Vector3> leftSide = new List<Vector3>();
        List<Vector3> rightSide = new List<Vector3>();
        List<Vector3> cutPoints = new List<Vector3>();

    }


}