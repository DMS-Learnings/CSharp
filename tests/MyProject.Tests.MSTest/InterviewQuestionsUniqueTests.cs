namespace MyProject.Tests.MSTest;

[TestClass]
public class InterviewQuestionsUniqueTests
{
    [DataTestMethod]
    [DataRow("leetcode", 0)]
    [DataRow("loveleetcode", 2)]
    [DataRow("aabbc", 4)]
    [DataRow("aab", 2)]
    [DataRow("aqewrasdfa", 1)]
    public void FirstUniqChar_ReturnsIndexOfFirstUniqueCharacter(string input, int expected)
    {
        Assert.AreEqual(expected, InterviewQuestionsUnique.FirstUniqChar(input));
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("aabb")]
    public void FirstUniqChar_NoUniqueCharacter_ReturnsNegativeOne(string input)
    {
        Assert.AreEqual(-1, global::InterviewQuestionsUnique.FirstUniqChar(input));
    }

    [TestMethod]
    public void FirstUniqChar_NullInput_ReturnsNegativeOne()
    {
        Assert.AreEqual(-1, global::InterviewQuestionsUnique.FirstUniqChar(null!));
    }

    [TestMethod]
    public void FirstUniqChar_SingleCharacter_ReturnsZero()
    {
        Assert.AreEqual(0, global::InterviewQuestionsUnique.FirstUniqChar("z"));
    }
}
