using System.Text.Json.Serialization;
using PartyGame.Contracts.BlindTest;
using PartyGame.Contracts.Buzzer;
using PartyGame.Contracts.OpenQuestion;
using PartyGame.Contracts.Pinpoint;
using PartyGame.Contracts.Quiz;
using PartyGame.Contracts.Top;

namespace PartyGame.Contracts;

/// <summary>
/// What the game master wants to do in the round in progress (reveal, next question…), handed by the server to the game
/// mode of the round. Its <c>type</c> names the intent.
/// </summary>
/// <remarks>
/// Each game mode declares its own derived intents here with <see cref="JsonDerivedTypeAttribute"/>: these lines are
/// part of registering the mode. The <c>type</c> of an intent is the one of the rounds of its mode, a dot, then the
/// name of the intent, such as <c>quiz.revealAnswer</c>: the clients tell from it which mode the intent belongs to. A
/// derived intent names the step it moves on from (question, phase), so that the mode rejects it as obsolete once the
/// game has moved on.
/// </remarks>
/// <param name="RoundId">
/// The round the intent is aimed at. The server rejects it without effect when that round is not the one in progress.
/// </param>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(QuizShowQuestion), "quiz.showQuestion")]
[JsonDerivedType(typeof(QuizShowChoice), "quiz.showChoice")]
[JsonDerivedType(typeof(QuizShowAllChoices), "quiz.showAllChoices")]
[JsonDerivedType(typeof(QuizRevealAnswer), "quiz.revealAnswer")]
[JsonDerivedType(typeof(QuizNextQuestion), "quiz.nextQuestion")]
[JsonDerivedType(typeof(QuizSkipQuestion), "quiz.skipQuestion")]
[JsonDerivedType(typeof(QuizShowImage), "quiz.showImage")]
[JsonDerivedType(typeof(BuzzerAskQuestion), "buzzer.askQuestion")]
[JsonDerivedType(typeof(BuzzerShowQuestion), "buzzer.showQuestion")]
[JsonDerivedType(typeof(BuzzerJudge), "buzzer.judge")]
[JsonDerivedType(typeof(BuzzerRevealAnswer), "buzzer.revealAnswer")]
[JsonDerivedType(typeof(BuzzerNextQuestion), "buzzer.nextQuestion")]
[JsonDerivedType(typeof(BuzzerShowImage), "buzzer.showImage")]
[JsonDerivedType(typeof(BlindTestPlay), "blindtest.play")]
[JsonDerivedType(typeof(BlindTestJudge), "blindtest.judge")]
[JsonDerivedType(typeof(BlindTestRevealAnswer), "blindtest.revealAnswer")]
[JsonDerivedType(typeof(BlindTestNextTrack), "blindtest.nextTrack")]
[JsonDerivedType(typeof(BlindTestSkipTrack), "blindtest.skipTrack")]
[JsonDerivedType(typeof(OpenQuestionShowQuestion), "openquestion.showQuestion")]
[JsonDerivedType(typeof(OpenQuestionSkipQuestion), "openquestion.skipQuestion")]
[JsonDerivedType(typeof(OpenQuestionJudge), "openquestion.judge")]
[JsonDerivedType(typeof(OpenQuestionRevealAnswer), "openquestion.revealAnswer")]
[JsonDerivedType(typeof(OpenQuestionNextQuestion), "openquestion.nextQuestion")]
[JsonDerivedType(typeof(OpenQuestionShowImage), "openquestion.showImage")]
[JsonDerivedType(typeof(TopAskQuestion), "top.askQuestion")]
[JsonDerivedType(typeof(TopJudge), "top.judge")]
[JsonDerivedType(typeof(TopRevealAnswers), "top.revealAnswers")]
[JsonDerivedType(typeof(TopNextQuestion), "top.nextQuestion")]
[JsonDerivedType(typeof(TopSkipQuestion), "top.skipQuestion")]
[JsonDerivedType(typeof(TopShowImage), "top.showImage")]
[JsonDerivedType(typeof(PinpointShowImage), "pinpoint.showImage")]
[JsonDerivedType(typeof(PinpointShowClue), "pinpoint.showClue")]
[JsonDerivedType(typeof(PinpointRevealTarget), "pinpoint.revealTarget")]
[JsonDerivedType(typeof(PinpointNextQuestion), "pinpoint.nextQuestion")]
[JsonDerivedType(typeof(PinpointSkipQuestion), "pinpoint.skipQuestion")]
public abstract record GameMasterRoundIntent(RoundId RoundId);
