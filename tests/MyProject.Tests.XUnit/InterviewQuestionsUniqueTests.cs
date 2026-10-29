namespace MyProject.Tests.XUnit;

public class InterviewQuestionsUniqueTests
{
    [Theory]
    [InlineData("leetcode", 0)]
    [InlineData("loveleetcode", 2)]
    [InlineData("aabbc", 4)]
    [InlineData("aab", 2)]
    public void FirstUniqChar_ReturnsIndexOfFirstUniqueCharacter(string input, int expected)
    {
        Assert.Equal(expected, global::InterviewQuestionsUnique.FirstUniqChar(input));
    }

    [Theory]
    [InlineData("")]
    [InlineData("aabb")]
    public void FirstUniqChar_NoUniqueCharacter_ReturnsNegativeOne(string input)
    {
        Assert.Equal(-1, global::InterviewQuestionsUnique.FirstUniqChar(input));
    }

    [Fact]
    public void FirstUniqChar_NullInput_ReturnsNegativeOne()
    {
        Assert.Equal(-1, global::InterviewQuestionsUnique.FirstUniqChar(null!));
    }

    [Fact]
    public void FirstUniqChar_SingleCharacter_ReturnsZero()
    {
        Assert.Equal(0, global::InterviewQuestionsUnique.FirstUniqChar("z"));
    }
}
