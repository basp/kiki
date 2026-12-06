namespace Kiki.Models;

using Common;
using Domain;

public sealed record TimeEntryItem(
    TypeId<TimeEntry> Id,
    string Description);