namespace PartyGame.Contracts;

/// <summary>
/// Why the hub refused to create or to rename a team. The console keeps what was typed and shows the reason.
/// </summary>
public enum NameTeamRefusal
{
    /// <summary>The name is empty, longer than 16 visible characters, or contains control or invisible characters.</summary>
    NameInvalid,

    /// <summary>Another team already has this name, ignoring case and accents.</summary>
    NameTaken,

    /// <summary>The game already has as many teams as it may.</summary>
    TooManyTeams,

    /// <summary>No team has this identifier.</summary>
    TeamUnknown,

    /// <summary>The server could not handle the request; the game master may try again.</summary>
    Failed,

    /// <summary>The message does not have the expected shape.</summary>
    MessageInvalid,
}
