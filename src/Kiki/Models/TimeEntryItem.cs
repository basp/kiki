namespace Kiki.Models;

using Domain;
using TypedIds;

public sealed record TimeEntryItem(
    TypeId<TimeEntry> Id,
    string Description);