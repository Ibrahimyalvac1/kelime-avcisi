using KelimeAvcisi.Business.Exceptions;
using KelimeAvcisi.Business.Services.Implementations;

namespace KelimeAvcisi.Tests;

public class WordEvaluatorTests
{
    private readonly WordEvaluator _evaluator = new();

    [Fact]
    public void Evaluate_ExactMatch_ReturnsAllGreen()
    {
        var result = _evaluator.Evaluate("KALEM", "KALEM");
        Assert.Equal("GGGGG", result);
    }

    [Fact]
    public void Evaluate_NoMatchingLetters_ReturnsAllBlack()
    {
        var result = _evaluator.Evaluate("KALEM", "BURUN");
        Assert.Equal("BBBBB", result);
    }

    [Theory]
    [InlineData("KALEM", "KELEK", "GBGGB")] // K=G, E(1)=B? Wait: K(0)=G, E(1)=Y? No: target=KALEM, guess=KELEK -> pos0 K==K(G), pos2 L==L(G), pos3 E==E(G). Remaining target: A(1), M(4). pos1 guess=E -> not in remaining(A,M) -> B! pos4 guess=K -> not in remaining(A,M) -> B! Result: GBGGB!
    [InlineData("ARABA", "AAAAA", "GBGBG")] // target=ARABA, guess=AAAAA -> pos0 A(G), pos2 A(G), pos4 A(G). Remaining target: R, B. pos1, pos3 guess=A -> B. Result: GBGBG!
    [InlineData("BABAN", "AABBA", "YGGYB")] // target=BABAN, guess=AABBA -> pos1 A(G), pos2 B(G). Remaining target: B(0), A(3), N(4). pos0 A->Y, pos3 B->Y, pos4 A->B. Result: YGGYB!
    public void Evaluate_RepeatedLetters_FollowsTwoPassRules(string target, string guess, string expected)
    {
        var result = _evaluator.Evaluate(target, guess);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("çilek", "ÇİLEK", "GGGGG")]
    [InlineData("ışıkı", "IŞIKI", "GGGGG")]
    [InlineData("güneş", "GÜNEŞ", "GGGGG")]
    public void Evaluate_TurkishCultureNormalization_HandlesSpecialCharacters(string target, string guess, string expected)
    {
        var result = _evaluator.Evaluate(target, guess);
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData("KISA")]
    [InlineData("UZUNNN")]
    [InlineData("KAL3M")]
    [InlineData("KA!EM")]
    public void NormalizeAndValidate_InvalidInput_ThrowsBusinessValidationException(string input)
    {
        Assert.Throws<BusinessValidationException>(() => _evaluator.NormalizeAndValidate(input));
    }
}
