namespace MyProject.Tests.XUnit;

public class CalculatorTests
{
    [Fact]
    public void Add_ReturnsSum()
    {
        var calculator = new Calculator();

        Assert.Equal(5, calculator.Add(2, 3));
    }

    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(0, -7, -7)]
    [InlineData(-8, -9, -17)]
    [InlineData(int.MinValue, int.MaxValue, -1)]
    public void Add_HandlesBoundaryValues(int left, int right, int expected)
    {
        var calculator = new Calculator();

        Assert.Equal(expected, calculator.Add(left, right));
    }

    [Theory]
    [InlineData(2, 3, 6)]
    [InlineData(-2, 3, -6)]
    [InlineData(-2, -3, 6)]
    [InlineData(0, 7, 0)]
    public void Multiply_ReturnsProduct(int left, int right, int expected)
    {
        var calculator = new Calculator();

        Assert.Equal(expected, calculator.Multiply(left, right));
    }

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(-12, 3, -4)]
    [InlineData(0, 7, 0)]
    public void Divide_ReturnsQuotient(int dividend, int divisor, int expected)
    {
        var calculator = new Calculator();

        Assert.Equal(expected, calculator.Divide(dividend, divisor));
    }

    [Fact]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        var calculator = new Calculator();

        Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));
    }

    [Theory]
    [InlineData(7, 2, 3)]
    [InlineData(-7, 2, -3)]
    [InlineData(7, -2, -3)]
    [InlineData(-7, -2, 3)]
    [InlineData(int.MinValue, 1, int.MinValue)]
    public void Divide_HandlesTruncationSignsAndBoundaryValues(int dividend, int divisor, int expected)
    {
        var calculator = new Calculator();

        Assert.Equal(expected, calculator.Divide(dividend, divisor));
    }

    [Fact]
    public void Divide_MinimumValueByNegativeOne_ThrowsOverflowException()
    {
        var calculator = new Calculator();

        Assert.Throws<OverflowException>(() => calculator.Divide(int.MinValue, -1));
    }
}

public class TreeNodeTests
{
    [Fact]
    public void DefaultConstructor_UsesDefaultValues()
    {
        var node = new TreeNode();

        Assert.Equal(0, node.Val);
        Assert.Null(node.Left);
        Assert.Null(node.Right);
    }

    [Fact]
    public void ValueConstructor_SetsValueAndLeavesChildrenNull()
    {
        var node = new TreeNode(7);

        Assert.Equal(7, node.Val);
        Assert.Null(node.Left);
        Assert.Null(node.Right);
    }

    [Fact]
    public void FullConstructor_SetsValueAndChildren()
    {
        var left = new TreeNode(2);
        var right = new TreeNode(3);

        var node = new TreeNode(1, left, right);

        Assert.Equal(1, node.Val);
        Assert.Same(left, node.Left);
        Assert.Same(right, node.Right);
    }

    [Fact]
    public void FullConstructor_AllowsNullChildrenAndExtremeValue()
    {
        var node = new TreeNode(int.MinValue, null, null);

        Assert.Equal(int.MinValue, node.Val);
        Assert.Null(node.Left);
        Assert.Null(node.Right);
    }

    [Fact]
    public void MaxDepth_NullTree_ReturnsZero()
    {
        Assert.Equal(0, InterviewSolutions.MaxDepth(null));
    }

    [Fact]
    public void MaxDepth_SingleNode_ReturnsOne()
    {
        var root = new TreeNode(1);

        Assert.Equal(1, InterviewSolutions.MaxDepth(root));
    }

    [Fact]
    public void MaxDepth_BalancedTree_ReturnsLongestPathLength()
    {
        var root = new TreeNode(
            1,
            new TreeNode(2, new TreeNode(4), new TreeNode(5)),
            new TreeNode(3));

        Assert.Equal(3, InterviewSolutions.MaxDepth(root));
    }

    [Fact]
    public void MaxDepth_SkewedTree_ReturnsNodeCountOnLongestPath()
    {
        var root = new TreeNode(
            1,
            null,
            new TreeNode(2, null, new TreeNode(3, null, new TreeNode(4))));

        Assert.Equal(4, InterviewSolutions.MaxDepth(root));
    }

    [Fact]
    public void MaxDepth_LeftOnlyTree_ReturnsLongestPathLength()
    {
        var root = new TreeNode(
            1,
            new TreeNode(2, new TreeNode(3), null),
            null);

        Assert.Equal(3, InterviewSolutions.MaxDepth(root));
    }
}

public class InterviewSolutionsTests
{
    [Theory]
    [InlineData("swiss", 'w')]
    [InlineData("aabbcdde", 'c')]
    [InlineData("aA", 'a')]
    [InlineData("x", 'x')]
    public void FindFirstNonRepeatedChar_ReturnsFirstUniqueCharacter(string input, char expected)
    {
        Assert.Equal(expected, global::InterviewSolutions.FindFirstNonRepeatedChar(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("aabbcc")]
    public void FindFirstNonRepeatedChar_NoUniqueCharacter_ReturnsNullCharacter(string input)
    {
        Assert.Equal('\0', global::InterviewSolutions.FindFirstNonRepeatedChar(input));
    }

    [Fact]
    public void FindFirstNonRepeatedChar_NullInput_ReturnsNullCharacter()
    {
        Assert.Equal('\0', global::InterviewSolutions.FindFirstNonRepeatedChar(null!));
    }

    [Theory]
    [InlineData("  hello  ", 'h')]
    [InlineData("!!a!!b", 'a')]
    [InlineData("ééø", 'ø')]
    public void FindFirstNonRepeatedChar_HandlesWhitespaceAndUnicode(string input, char expected)
    {
        Assert.Equal(expected, global::InterviewSolutions.FindFirstNonRepeatedChar(input));
    }
}