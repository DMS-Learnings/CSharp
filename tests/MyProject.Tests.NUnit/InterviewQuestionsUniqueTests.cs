namespace MyProject.Tests.NUnit;

[TestFixture]
public class InterviewQuestionsUniqueTests
{
    [TestCase("leetcode", 0)]
    [TestCase("loveleetcode", 2)]
    [TestCase("aabbc", 4)]
    [TestCase("aab", 2)]
    public void FirstUniqChar_ReturnsIndexOfFirstUniqueCharacter(string input, int expected)
    {
        Assert.That(global::InterviewQuestionsUnique.FirstUniqChar(input), Is.EqualTo(expected));
    }

    [TestCase("")]
    [TestCase("aabb")]
    public void FirstUniqChar_NoUniqueCharacter_ReturnsNegativeOne(string input)
    {
        Assert.That(global::InterviewQuestionsUnique.FirstUniqChar(input), Is.EqualTo(-1));
    }

    [Test]
    public void FirstUniqChar_NullInput_ReturnsNegativeOne()
    {
        Assert.That(global::InterviewQuestionsUnique.FirstUniqChar(null!), Is.EqualTo(-1));
    }

    [Test]
    public void FirstUniqChar_SingleCharacter_ReturnsZero()
    {
        Assert.That(global::InterviewQuestionsUnique.FirstUniqChar("z"), Is.Zero);
    }
}
