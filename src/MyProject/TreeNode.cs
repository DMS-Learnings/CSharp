namespace MyProject;

// Definition for a binary tree node.
public class TreeNode {
    public int Val { get; }
    public TreeNode? Left { get; }
    public TreeNode? Right { get; }
    
    public TreeNode() { }
    public TreeNode(int val) { Val = val; }
    public TreeNode(int val, TreeNode? left, TreeNode? right) {
        Val = val;
        Left = left;
        Right = right;
    }
}

public class InterviewSolutions {

    public static int MaxDepth(TreeNode? root) {
        // Base case: if the tree/subtree is empty, its depth is 0
        if (root == null) {
            return 0;
        }
        
        // Recursively find the depth of the left and right subtrees
        int leftDepth = MaxDepth(root.Left);
        int rightDepth = MaxDepth(root.Right);
        
        // The max depth of the current node is 1 (itself) plus the maximum of its subtrees
        return System.Math.Max(leftDepth, rightDepth) + 1;
    }
}