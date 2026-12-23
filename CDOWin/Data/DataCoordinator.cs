using CDO.Core.DTOs.Clients;
using CDO.Core.DTOs.Counselors;
using CDO.Core.DTOs.Employers;
using CDO.Core.DTOs.Placements;
using CDO.Core.DTOs.Reminders;
using CDO.Core.DTOs.SAs;
using CDO.Core.Interfaces;
using CDO.Core.Models;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace CDOWin.Data;

public class DataCoordinator {
    // =========================
    // Services
    // =========================
    private readonly IClientService _clients;
    private readonly ICounselorService _counselors;
    private readonly IEmployerService _employers;
    private readonly IPlacementService _placements;
    private readonly IReminderService _reminders;
    private readonly IServiceAuthorizationService _sas;
    private readonly IStateService _states;
    private readonly DataInvalidationService _invalidationService;

    // =========================
    // Public Fields
    // =========================
    public CachedList<ClientStub> Clients { get; } = new();
    public CachedList<CounselorStub> Counselors { get; } = new();
    public CachedList<EmployerSummary> Employers { get; } = new();
    public CachedList<PlacementSummary> Placements { get; } = new();
    public CachedList<ReminderDetail> Reminders { get; } = new();
    public CachedList<SASummary> SAs { get; } = new();
    public CachedList<State> States { get; } = new();

    // =========================
    // TTLs
    // =========================
    private static readonly TimeSpan ClientTTL = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan CounselorTTL = TimeSpan.FromMinutes(10);
    private static readonly TimeSpan EmployerTTL = TimeSpan.FromHours(1);
    private static readonly TimeSpan PlacementTTL = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan ReminderTTL = TimeSpan.FromSeconds(45);
    private static readonly TimeSpan SATTL = TimeSpan.FromMinutes(5);
    private static readonly TimeSpan StateTTL = TimeSpan.FromDays(365);

    // =========================
    // Constructor
    // =========================
    public DataCoordinator(
        IClientService clients,
        ICounselorService counselors,
        IEmployerService employers,
        IPlacementService placements,
        IReminderService reminders,
        IServiceAuthorizationService sas,
        IStateService states,
        DataInvalidationService invalidationService) {
        _clients = clients;
        _counselors = counselors;
        _employers = employers;
        _placements = placements;
        _reminders = reminders;
        _sas = sas;
        _states = states;
        _invalidationService = invalidationService;

        _invalidationService.ClientsInvalidated += InvalidateClients;
        _invalidationService.SAsInvalidated += InvalidateSAs;
        _invalidationService.PlacementsInvalidated += InvalidatePlacements;
    }

    // =========================
    // Invalidation Methods
    // =========================
    private void InvalidateClients() => Clients.Invalidate();
    private void InvalidatePlacements() => Placements.Invalidate();
    private void InvalidateSAs() => SAs.Invalidate();

    // =========================
    // Update Methods
    // =========================
    public async Task<IReadOnlyList<ClientStub>> GetClientsAsync(string? query, bool active, bool force = false) {
        if (force || Clients.IsStale(ClientTTL)) {
            var data = await _clients.GetClientStubsAsync(query, active);
            if (data != null) Clients.Update(data);
        }

        return Clients.Data ?? [];
    }

    public async Task<IReadOnlyList<CounselorStub>> GetCounselorsAsync(string? query, bool force = false) {
        if (force || Counselors.IsStale(CounselorTTL)) {
            var data = await _counselors.GetCounselorStubsAsync(query);
            if (data != null) Counselors.Update(data);
        }

        return Counselors.Data ?? [];
    }

    public async Task<IReadOnlyList<EmployerSummary>> GetEmployerSummariesAsync(bool force = false) {
        if (force || Employers.IsStale(EmployerTTL)) {
            var data = await _employers.GetAllEmployerSummariesAsync();
            if (data != null) Employers.Update(data);
        }

        return Employers.Data ?? [];
    }

    public async Task<IReadOnlyList<PlacementSummary>> GetPlacementSummariesAsync(string? query, bool active, bool force = false) {
        if (force || Placements.IsStale(PlacementTTL)) {
            var data = await _placements.GetAllPlacementSummariesAsync(query, active);
            if (data != null) Placements.Update(data);
        }

        return Placements.Data ?? [];
    }

    public async Task<IReadOnlyList<ReminderDetail>> GetRemindersAsync(CancellationToken ct = default, bool force = false) {
        if (force || Reminders.IsStale(ReminderTTL)) {
            var data = await _reminders.GetAllRemindersAsync(ct);
            if (data != null) Reminders.Update(data);
        }

        return Reminders.Data ?? [];
    }

    public async Task<IReadOnlyList<SASummary>> GetSAsAsync(string? query, bool active, bool force = false) {
        if (force || SAs.IsStale(SATTL)) {
            var data = await _sas.GetAllServiceAuthorizationsAsync(query, active);
            if (data != null) SAs.Update(data);
        }

        return SAs.Data ?? [];
    }

    public async Task<IReadOnlyList<State>> GetStatesAsync(bool force = false) {
        if (force || States.IsStale(StateTTL)) {
            var data = await _states.GetAllStatesAsync();
            if (data != null) States.Update(data);
        }

        return States.Data ?? [];
    }
}
