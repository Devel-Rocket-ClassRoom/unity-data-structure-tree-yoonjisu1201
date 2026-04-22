using System;
using System.Collections.Generic;
using UnityEngine;

public class BSTManager : MonoBehaviour
{
    private TreeNode<int, object> root;

    public GameObject nodePrefab;
    public float horizontalSpacing = 2.0f;
    public float verticalSpacing = 2.0f;

    private readonly Dictionary<object, Vector3> nodePositions = new();

    void Start()
    {
        // 테스트
        Insert(5, "Root");
        Insert(3, "Left child");
        Insert(7, "Right child");
        Insert(4, "Grandchild");

    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Visualize();
        }
    }
    public void Insert(int key, object value)
    {
        root = InsertRecursive(root, key, value);
    }

    private TreeNode<int, object> InsertRecursive(TreeNode<int, object> node, int key, object value)
    {
        if (node == null)
        {
            return new TreeNode<int, object>(key, value);
        }

        if (key < node.Key)
        {
            node.Left = InsertRecursive(node.Left, key, value);
        }
        else if (key > node.Key)
        {
            node.Right = InsertRecursive(node.Right, key, value);
        }
        return node;
    }

    private void AssignPositionsInOrder<TKey, TValue>(
    TreeNode<TKey, TValue> node,
    int depth,
    ref int xIndex)
    {
        if (node == null) return;

        AssignPositionsInOrder(node.Left, depth + 1, ref xIndex);
        nodePositions[node] = new Vector3(xIndex * horizontalSpacing, -depth * verticalSpacing, 0f);
        xIndex++;

        AssignPositionsInOrder(node.Right, depth + 1, ref xIndex);
    }

    private void InstantiateSubtree(TreeNode<int, object> node)
    {
        if (node == null) return;

        Vector3 pos = nodePositions[node];
        GameObject go = Instantiate(nodePrefab, pos, Quaternion.identity);
        go.GetComponentInChildren<TMPro.TMP_Text>().text = node.Key.ToString();

        if (node.Left != null)
        {
            InstantiateSubtree(node.Left);

            LineRenderer lr = go.transform.Find("LeftLine").GetComponent<LineRenderer>();
            lr.SetPosition(0, pos);
            lr.SetPosition(1, nodePositions[node.Left]);
        }
        if (node.Right != null)
        {
            InstantiateSubtree(node.Right);

            LineRenderer lr = go.transform.Find("RightLine").GetComponent<LineRenderer>();
            lr.SetPosition(0, pos);
            lr.SetPosition(1, nodePositions[node.Right]);
        }
    }
    public void Visualize()
    {
        int xIndex = 0;
        nodePositions.Clear();
        AssignPositionsInOrder(root, 0, ref xIndex);

        InstantiateSubtree(root);
    }
}
