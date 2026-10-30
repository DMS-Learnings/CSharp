namespace MyProject.Tests.NUnit;

[TestFixture]
public class CalculatorTests
{
    [Test]
    public void Add_ReturnsSum()
    {
        var calculator = new Calculator();

        Assert.That(calculator.Add(2, 3), Is.EqualTo(5));
    }

    [TestCase(0, 0, 0)]
    [TestCase(0, -7, -7)]
    [TestCase(-8, -9, -17)]
    [TestCase(int.MinValue, int.MaxValue, -1)]
    public void Add_HandlesBoundaryValues(int left, int right, int expected)
    {
        var calculator = new Calculator();

        Assert.That(calculator.Add(left, right), Is.EqualTo(expected));
    }

    [TestCase(2, 3, 6)]
    [TestCase(-2, 3, -6)]
    [TestCase(-2, -3, 6)]
    [TestCase(0, 7, 0)]
    public void Multiply_ReturnsProduct(int left, int right, int expected)
    {
        var calculator = new Calculator();

        Assert.That(calculator.Multiply(left, right), Is.EqualTo(expected));
    }

    [TestCase(10, 2, 5)]
    [TestCase(-12, 3, -4)]
    [TestCase(0, 7, 0)]
    public void Divide_ReturnsQuotient(int dividend, int divisor, int expected)
    {
        var calculator = new Calculator();

        Assert.That(calculator.Divide(dividend, divisor), Is.EqualTo(expected));
    }

    [Test]
    public void Divide_ByZero_ThrowsDivideByZeroException()
    {
        var calculator = new Calculator();

        Assert.Throws<DivideByZeroException>(() => calculator.Divide(10, 0));
    }

    [TestCase(7, 2, 3)]
    [TestCase(-7, 2, -3)]
    [TestCase(7, -2, -3)]
    [TestCase(-7, -2, 3)]
    [TestCase(int.MinValue, 1, int.MinValue)]
    public void Divide_HandlesTruncationSignsAndBoundaryValues(int dividend, int divisor, int expected)
    {
        var calculator = new Calculator();

        Assert.That(calculator.Divide(dividend, divisor), Is.EqualTo(expected));
    }

    [Test]
    public void Divide_MinimumValueByNegativeOne_ThrowsOverflowException()
    {
        var calculator = new Calculator();

        Assert.Throws<OverflowException>(() => calculator.Divide(int.MinValue, -1));
    }
}

[TestFixture]
public class TreeNodeTests
{
    [Test]
    public void DefaultConstructor_UsesDefaultValues()
    {
        var node = new TreeNode();

        Assert.That(node.Val, Is.EqualTo(0));
        Assert.That(node.Left, Is.Null);
        Assert.That(node.Right, Is.Null);
    }

    [Test]
    public void ValueConstructor_SetsValueAndLeavesChildrenNull()
    {
        var node = new TreeNode(7);

        Assert.That(node.Val, Is.EqualTo(7));
        Assert.That(node.Left, Is.Null);
        Assert.That(node.Right, Is.Null);
    }

    [Test]
    public void FullConstructor_SetsValueAndChildren()
    {
        var left = new TreeNode(2);
        var right = new TreeNode(3);

        var node = new TreeNode(1, left, right);

        Assert.That(node.Val, Is.EqualTo(1));
        Assert.That(node.Left, Is.SameAs(left));
        Assert.That(node.Right, Is.SameAs(right));
    }

    [Test]
    public void FullConstructor_AllowsNullChildrenAndExtremeValue()
    {
        var node = new TreeNode(int.MinValue, null, null);

        Assert.That(node.Val, Is.EqualTo(int.MinValue));
        Assert.That(node.Left, Is.Null);
        Assert.That(node.Right, Is.Null);
    }

    [Test]
    public void MaxDepth_NullTree_ReturnsZero()
    {
        Assert.That(InterviewSolutions.MaxDepth(null), Is.Zero);
    }

    [Test]
    public void MaxDepth_SingleNode_ReturnsOne()
    {
        var root = new TreeNode(1);

        Assert.That(InterviewSolutions.MaxDepth(root), Is.EqualTo(1));
    }

    [Test]
    public void MaxDepth_BalancedTree_ReturnsLongestPathLength()
    {
        var root = new TreeNode(
            1,
            new TreeNode(2, new TreeNode(4), new TreeNode(5)),
            new TreeNode(3));

        Assert.That(InterviewSolutions.MaxDepth(root), Is.EqualTo(3));
    }

    [Test]
    public void MaxDepth_SkewedTree_ReturnsNodeCountOnLongestPath()
    {
        var root = new TreeNode(
            1,
            null,
            new TreeNode(2, null, new TreeNode(3, null, new TreeNode(4))));

        Assert.That(InterviewSolutions.MaxDepth(root), Is.EqualTo(4));
    }

    [Test]
    public void MaxDepth_LeftOnlyTree_ReturnsLongestPathLength()
    {
        var root = new TreeNode(
            1,
            new TreeNode(2, new TreeNode(3), null),
            null);

        Assert.That(InterviewSolutions.MaxDepth(root), Is.EqualTo(3));
    }
}

[TestFixture]
public class InterviewSolutionsTests
{
    [TestCase("swiss", 'w')]
    [TestCase("aabbcdde", 'c')]
    [TestCase("aA", 'a')]
    [TestCase("x", 'x')]
    public void FindFirstNonRepeatedChar_ReturnsFirstUniqueCharacter(string input, char expected)
    {
        Assert.That(global::InterviewSolutions.FindFirstNonRepeatedChar(input), Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("aabbcc")]
    public void FindFirstNonRepeatedChar_NoUniqueCharacter_ReturnsNullCharacter(string input)
    {
        Assert.That(global::InterviewSolutions.FindFirstNonRepeatedChar(input), Is.EqualTo('\0'));
    }

    [Test]
    public void FindFirstNonRepeatedChar_NullInput_ReturnsNullCharacter()
    {
        Assert.That(global::InterviewSolutions.FindFirstNonRepeatedChar(null!), Is.EqualTo('\0'));
    }

    [TestCase("  hello  ", 'h')]
    [TestCase("!!a!!b", 'a')]
    [TestCase("ééø", 'ø')]
    public void FindFirstNonRepeatedChar_HandlesWhitespaceAndUnicode(string input, char expected)
    {
        Assert.That(global::InterviewSolutions.FindFirstNonRepeatedChar(input), Is.EqualTo(expected));
    }
}