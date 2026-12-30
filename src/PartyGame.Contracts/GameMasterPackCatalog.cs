using System.Collections.Immutable;

namespace PartyGame.Contracts;

/// <summary>
/// The packs the game master may choose from in the lobby, as the server last loaded them from its pack directory.
/// </summary>
/// <param name="Directory">The full path of the pack directory, so that the game master knows where the packs are read.</param>
/// <param name="Packs">Every pack found there, valid or not, in the ordinal order of their identifier.</param>
/// <param name="GlobalProblems">
/// The problems found in <c>global.json</c>, at the root of the pack directory: none when it is valid or absent. With any, the
/// game goes on with the title and the sounds of the build.
/// </param>
/// <param name="HasIntro">Whether a valid <c>global.json</c> defines slides of introduction, which can then be played again.</param>
public sealed record GameMasterPackCatalog(string Directory, ImmutableArray<GameMasterPack> Packs, ImmutableArray<PackProblem> GlobalProblems, bool HasIntro);
