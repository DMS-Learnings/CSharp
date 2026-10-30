namespace MyProject.Tests.MSTest;

[TestClass]
public class CalculatorTests
{
    [TestMethod]
    public void Add_ReturnsSum()
    {
        var calculator = new Calculator();

        Assert.AreEqual(5, calculator.Add(2, 3));
    }

    [DataTestMethod]
    [DataRow(0, 0, 0)]
    [DataRow(0, -7, -7)]
    [DataRow(-8, -9, -17)]
    [DataRow(int.MinValue, int.MaxValue, -1)]
    public void Add_HandlesBoundaryValues(int left, int right, int expected)
    {
        var calculator = new Calculator();

        Assert.AreEqual(expected, calculator.Add(left, right));
    }

    [DataTestMethod]
    [DataRow(2, 3, 6)]
    [DataRow(-2, 3, -6)]
    [DataRow(-2, -3, 6)]
    [DataRow(0, 7, 0)]
    public void Multiply_ReturnsProduct(int left, int right, int expected)
    {
        var calculator = new Calculator();

        Assert.AreEqual(expected, calculator.Multiply(left, right));
    }

    [DataTestMethod]
    [DataRow(10, 2, 5)]
    [DataRow(-12, 3, -4)]
    [DataRow(0, 7, 0)]
    public void Divide_ReturnsQuotient(int dividend, int divisor, int expected)
    {
        var calculator = new Calculator();

        Assert.AreEqual(expected, calculator.Divide(dividend, divisor));
    }

    [TestMethod]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        var calculator = new Calculator();

        Assert.ThrowsException<DivideByZeroException>(() => calculator.Divide(10, 0));
    }

    [DataTestMethod]
    [DataRow(7, 2, 3)]
    [DataRow(-7, 2, -3)]
    [DataRow(7, -2, -3)]
    [DataRow(-7, -2, 3)]
    [DataRow(int.MinValue, 1, int.MinValue)]
    public void Divide_HandlesTruncationSignsAndBoundaryValues(int dividend, int divisor, int expected)
    {
        var calculator = new Calculator();

        Assert.AreEqual(expected, calculator.Divide(dividend, divisor));
    }

    [TestMethod]
    public void Divide_MinimumValueByNegativeOne_ThrowsOverflowException()
    {
        var calculator = new Calculator();

        Assert.ThrowsException<OverflowException>(() => calculator.Divide(int.MinValue, -1));
    }
}

[TestClass]
public class TreeNodeTests
{
    [TestMethod]
    public void DefaultConstructor_UsesDefaultValues()
    {
        var node = new TreeNode();

        Assert.AreEqual(0, node.Val);
        Assert.IsNull(node.Left);
        Assert.IsNull(node.Right);
    }

    [TestMethod]
    public void ValueConstructor_SetsValueAndLeavesChildrenNull()
    {
        var node = new TreeNode(7);

        Assert.AreEqual(7, node.Val);
        Assert.IsNull(node.Left);
        Assert.IsNull(node.Right);
    }

    [TestMethod]
    public void FullConstructor_SetsValueAndChildren()
    {
        var left = new TreeNode(2);
        var right = new TreeNode(3);

        var node = new TreeNode(1, left, right);

        Assert.AreEqual(1, node.Val);
        Assert.AreSame(left, node.Left);
        Assert.AreSame(right, node.Right);
    }

    [TestMethod]
    public void FullConstructor_AllowsNullChildrenAndExtremeValue()
    {
        var node = new TreeNode(int.MinValue, null, null);

        Assert.AreEqual(int.MinValue, node.Val);
        Assert.IsNull(node.Left);
        Assert.IsNull(node.Right);
    }

    [TestMethod]
    public void MaxDepth_NullTree_ReturnsZero()
    {
        Assert.AreEqual(0, InterviewSolutions.MaxDepth(null));
    }

    [TestMethod]
    public void MaxDepth_SingleNode_ReturnsOne()
    {
        var root = new TreeNode(1);

        Assert.AreEqual(1, InterviewSolutions.MaxDepth(root));
    }

    [TestMethod]
    public void MaxDepth_BalancedTree_ReturnsLongestPathLength()
    {
        var root = new TreeNode(
            1,
            new TreeNode(2, new TreeNode(4), new TreeNode(5)),
            new TreeNode(3));

        Assert.AreEqual(3, InterviewSolutions.MaxDepth(root));
    }

    [TestMethod]
    public void MaxDepth_SkewedTree_ReturnsNodeCountOnLongestPath()
    {
        var root = new TreeNode(
            1,
            null,
            new TreeNode(2, null, new TreeNode(3, null, new TreeNode(4))));

        Assert.AreEqual(4, InterviewSolutions.MaxDepth(root));
    }

    [TestMethod]
    public void MaxDepth_LeftOnlyTree_ReturnsLongestPathLength()
    {
        var root = new TreeNode(
            1,
            new TreeNode(2, new TreeNode(3), null),
            null);

        Assert.AreEqual(3, InterviewSolutions.MaxDepth(root));
    }
}

[TestClass]
public class InterviewSolutionsTests
{
    [DataTestMethod]
    [DataRow("swiss", 'w')]
    [DataRow("aabbcdde", 'c')]
    [DataRow("aA", 'a')]
    [DataRow("x", 'x')]
    public void FindFirstNonRepeatedChar_ReturnsFirstUniqueCharacter(string input, char expected)
    {
        Assert.AreEqual(expected, global::InterviewSolutions.FindFirstNonRepeatedChar(input));
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("aabbcc")]
    public void FindFirstNonRepeatedChar_NoUniqueCharacter_ReturnsNullCharacter(string input)
    {
        Assert.AreEqual('\0', global::InterviewSolutions.FindFirstNonRepeatedChar(input));
    }

    [TestMethod]
    public void FindFirstNonRepeatedChar_NullInput_ReturnsNullCharacter()
    {
        Assert.AreEqual('\0', global::InterviewSolutions.FindFirstNonRepeatedChar(null!));
    }

    [DataTestMethod]
    [DataRow("  hello  ", 'h')]
    [DataRow("!!a!!b", 'a')]
    [DataRow("ééø", 'ø')]
    public void FindFirstNonRepeatedChar_HandlesWhitespaceAndUnicode(string input, char expected)
    {
        Assert.AreEqual(expected, global::InterviewSolutions.FindFirstNonRepeatedChar(input));
    }
}