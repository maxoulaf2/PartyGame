namespace PartyGame.Bots;

/// <summary>
/// What the bots of a run did, shared by all of them: they update it from their own threads.
/// </summary>
internal sealed class BotStats
{
    private readonly Lock _gate = new();
    private readonly List<double> _delays = [];

    // Per buzzer opening: the earliest press of a fast bot, and that of the winner, in server time.
    private readonly Dictionary<object, (long? EarliestFast, long? Winner)> _openings = [];
    private int _sent;
    private int _rejected;
    private int _reconnections;

    public int Sent => Volatile.Read(ref _sent);

    public int Rejected => Volatile.Read(ref _rejected);

    public int Reconnections => Volatile.Read(ref _reconnections);

    public void IntentSent() => Interlocked.Increment(ref _sent);

    public void IntentRejected() => Interlocked.Increment(ref _rejected);

    public void Reconnected() => Interlocked.Increment(ref _reconnections);

    /// <summary>
    /// Records the time between the sending of an intent and the snapshot that reflects it.
    /// </summary>
    public void BroadcastDelay(TimeSpan delay)
    {
        lock (_gate)
        {
            _delays.Add(delay.TotalMilliseconds);
        }
    }

    /// <summary>Records a buzz sent.</summary>
    /// <param name="opening">The buzzer opening it is aimed at.</param>
    /// <param name="pressedAt">When the bot pressed, in server time (milliseconds).</param>
    /// <param name="fast">
    /// Whether a fast bot pressed: they all press as the buzzer opens and never drop their connection, so their buzzes
    /// arrive within the arbitration window and the earliest of them must win.
    /// </param>
    public void Buzzed(object opening, long pressedAt, bool fast)
    {
        lock (_gate)
        {
            var current = _openings.GetValueOrDefault(opening);
            if (fast && (current.EarliestFast is null || pressedAt < current.EarliestFast))
            {
                _openings[opening] = current with { EarliestFast = pressedAt };
            }
        }
    }

    /// <summary>Records the press of the bot that won <paramref name="opening"/>.</summary>
    public void WonBuzz(object opening, long pressedAt)
    {
        lock (_gate)
        {
            _openings[opening] = _openings.GetValueOrDefault(opening) with { Winner = pressedAt };
        }
    }

    /// <summary>The openings a fast bot pressed and someone won.</summary>
    public int Arbitrations
    {
        get
        {
            lock (_gate)
            {
                return _openings.Values.Count(o => o is { EarliestFast: not null, Winner: not null });
            }
        }
    }

    /// <summary>The arbitrations won by a later press than that of a fast bot: the order of arrival prevailed.</summary>
    public int UnfairArbitrations
    {
        get
        {
            lock (_gate)
            {
                return _openings.Values.Count(o => o.EarliestFast < o.Winner);
            }
        }
    }

    public string Summary(int connected, int total)
    {
        double[] delays;
        lock (_gate)
        {
            delays = [.. _delays.Order()];
        }

        var broadcast = delays.Length == 0
            ? "délai de diffusion : aucune mesure"
            : $"délai de diffusion : médiane {Percentile(delays, 50):0} ms, 95e centile {Percentile(delays, 95):0} ms";
        return $"{connected}/{total} bots connectés · {Sent} intentions envoyées · {Rejected} rejetées · {Reconnections} reconnexions · {broadcast}";
    }

    /// <summary>The nearest-rank percentile of sorted values.</summary>
    private static double Percentile(double[] sorted, int percent) =>
        sorted[Math.Max(0, (int)Math.Ceiling(percent / 100.0 * sorted.Length) - 1)];
}
