using UnityEngine;

public class TreeTest : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var bst = new BinarySearchTree<string, string>();
        bst["222"] = "ABC";
        bst["111"] = "ASDASD";
        bst["333"] = "ASDWQ";
        bst["112"] = "FQFWQ";
        bst["110"] = "GREW";
        bst["332"] = "UTIYT";
        bst["334"] = "UTIYT";
        bst["335"] = "UTIYT";

        // foreach (var pair in bst)
        // {
        //     Debug.Log(pair);
        // }

        // Debug.Log($"123 Contains: {bst.ContainsKey("123")}");
        // bst.Remove("123");
        // Debug.Log($"123 Contains: {bst.ContainsKey("123")}");

        // foreach (var pair in bst.InOrderTraversal())
        // {
        //     Debug.Log(pair);
        // }

        // foreach (var pair in bst.InOrderTraversal())
        // {
        //     Debug.Log(pair);
        // }

        // foreach (var pair in bst.InOrderTraversal())
        // {
        //     Debug.Log(pair);
        // }

        foreach (var pair in bst.LevelOrderTraversal())
        {
            Debug.Log(pair);
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}