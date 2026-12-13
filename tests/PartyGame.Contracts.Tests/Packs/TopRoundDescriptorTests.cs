using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using PartyGame.Contracts.Packs;

namespace PartyGame.Contracts.Tests.Packs;

public sealed class TopRoundDescriptorTests
{
    [Fact]
    public void Deserialize_CompleteTopRound_ReadsEveryProperty()
    {
        var top = ReadRound("""{"type":"top","title":"Le top","points":100,"rankBonus":50,"penaltySeconds":5,"questions":[{"text":"Les films de 2027","answers":["Un","Deux"],"image":"images/affiche.png"}]}""");

        Assert.Equal("Le top", top.Title);
        Assert.Equal((100, 50, 5), (top.Points, top.RankBonus, top.PenaltySeconds));
        var question = Assert.Single(top.Questions);
        Assert.Equal("Les films de 2027", question.Text);
        Assert.Equal(["Un", "Deux"], question.Answers);
        Assert.Equal(new MediaPath("images/affiche.png"), question.Image);
    }

    [Fact]
    public void Deserialize_TopRoundWithoutOptionalProperties_UsesDefaults()
    {
        var top = ReadRound("""{"type":"top","title":"Le top","questions":[{"text":"Question ?","answers":["Un","Deux"]}]}""");

        Assert.Equal((200, 300, 10), (top.Points, top.RankBonus, top.PenaltySeconds));
        Assert.Null(Assert.Single(top.Questions).Image);
    }

    [Theory]
    [InlineData("""{"type":"top","title":"Le top"}""")]
    [InlineData("""{"type":"top","title":"Le top","questions":[{"text":"Question ?"}]}""")]
    [InlineData("""{"type":"top","title":"Le top","questions":[{"answers":["Un","Deux"]}]}""")]
    [InlineData("""{"type":"top","title":"Le top","questions":[{"text":"Question ?","answers":"Un"}]}""")]
    [InlineData("""{"type":"top","title":"Le top","questions":[{"text":"Question ?","answers":["Un","Deux"],"answer":"Un"}]}""")]
    public void Deserialize_MissingMistypedOrUnknownProperty_Throws(string round) =>
        Assert.Throws<JsonException>(() => ReadRound(round));

    [Fact]
    public void Validate_ValidRoundAndQuestion_ReportNothing()
    {
        Assert.Empty(Validate(Round()));
        Assert.Empty(Validate(Question()));
    }

    [Theory]
    [InlineData(-1, 0, 0, nameof(TopRoundDescriptor.Points))]
    [InlineData(0, 10_001, 0, nameof(TopRoundDescriptor.RankBonus))]
    [InlineData(0, 0, 61, nameof(TopRoundDescriptor.PenaltySeconds))]
    public void Validate_ValueOutOfBounds_ReportsIt(int points, int rankBonus, int penaltySeconds, string property) =>
        Assert.Equal([property], Validate(Round() with { Points = points, RankBonus = rankBonus, PenaltySeconds = penaltySeconds }));

    [Theory]
    [InlineData(1)]
    [InlineData(11)]
    public void Validate_AnswerCountOutOfBounds_ReportsAnswers(int count) =>
        Assert.Equal([nameof(TopQuestion.Answers)], Validate(Question() with { Answers = [.. Enumerable.Range(1, count).Select(i => $"Réponse {i}")] }));

    private static TopRoundDescriptor ReadRound(string round) =>
        Assert.IsType<TopRoundDescriptor>(Assert.Single(
            (JsonSerializer.Deserialize<PackDescriptor>($$"""{"formatVersion":1,"title":"Soirée","rounds":[{{round}}]}""", PackJsonOptions.Default)
             ?? throw new InvalidOperationException("The descriptor is null.")).Rounds));

    private static TopRoundDescriptor Round() => new() { Title = "Le top", Questions = [Question()] };

    private static TopQuestion Question() => new() { Text = "Les pays les plus peuplés", Answers = ["Inde", "Chine"] };

    // The same attributes produce the schema constraints. The validator checks one object, not the objects it contains.
    private static List<string> Validate(object instance)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(instance, new ValidationContext(instance), results, validateAllProperties: true);
        return [.. results.SelectMany(r => r.MemberNames)];
    }
}
