using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;


public class TreeNodeVisualization : MonoBehaviour
{
    public TreeNode<string, string> root;

    public TMPro.TextMeshPro text;
    public LineRenderer leftLine;
    public LineRenderer rightLine;

    public Transform leftChild; 
    public Transform rightChild;

    public TreeNodeVisualization()
    {
        
    }
    public int size = 5;

    private void Update()
    {
        if (leftLine != null || leftChild != null)
        {
            leftLine.positionCount = 2;
            leftLine.SetPosition(0, transform.position);
            leftLine.SetPosition(0, leftChild.position);
        }
        if (rightLine != null || rightChild != null)
        {
            rightLine.positionCount = 2;
            rightLine.SetPosition(0, transform.position);
            rightLine.SetPosition(0, rightChild.position);
        }
    }
    public void DrowRenderer()
    {

    }

}
