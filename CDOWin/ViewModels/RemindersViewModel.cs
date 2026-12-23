using CDO.Core.DTOs.Clients;
using CDO.Core.DTOs.Reminders;
using CDO.Core.ErrorHandling;
using CDO.Core.Interfaces;
using CDOWin.Data;
using CDOWin.Services;
using CDOWin.Views.Reminders;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CDOWin.ViewModels;

public partial class RemindersViewModel : ObservableObject {

    // =========================
    // Dependencies
    // =========================
    private readonly IReminderService _service;
    private readonly DataCoordinator _dataCoordinator;
    private readonly ClientSelectionService _selectionService;
    private readonly DispatcherQueue _dispatcher;
    private readonly AppSuspensionService _suspensionService;

    // =========================
    // Private Backing Fields
    // =========================
    private IReadOnlyList<ReminderDetail> _cache = [];
    private RemindersFilter _filter = RemindersFilter.All;
    private DispatcherTimer _refreshTimer;
    private DateTime _selectedDate = DateTime.Now;
    private bool delaying = false;
    private CancellationTokenSource _ctSource = new();
    private int _dataHash = 0;

    // =========================
    // UI State
    // =========================
    [ObservableProperty]
    public partial ObservableCollection<ReminderDetail> FilteredList { get; private set; } = [];

    [ObservableProperty]
    public partial ObservableCollection<ReminderDetail> ClientSpecific { get; private set; } = [];

    [ObservableProperty]
    public partial string SearchQuery { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EndText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool FilteredByActive { get; set; } = false;

    public RemindersFilter Filter {
        get => _filter;
        set {
            if (SetProperty(ref _filter, value)) {
                _dispatcher.TryEnqueue(ApplyFilter);
            }
        }
    }

    // =========================
    // Constructor
    // =========================
    public RemindersViewModel(DataCoordinator dataCoordinator, IReminderService service, ClientSelectionService clientSelectionService, AppSuspensionService suspensionService) {
        _service = service;
        _dataCoordinator = dataCoordinator;

        _selectionService = clientSelectionService;
        _dispatcher = DispatcherQueue.GetForCurrentThread();

        _selectionService.SelectedClientChanged += OnClientChanged;
        _selectionService.NewReminderCreated += OnReminderCreated;

        _suspensionService = suspensionService;
        _suspensionService.SuspensionRequested += OnSuspension;
        _suspensionService.ResumeRequested += OnResumeAsync;

        _refreshTimer = new DispatcherTimer {
            Interval = TimeSpan.FromSeconds(30)
        };

        _refreshTimer.Tick += async (_, _) => await LoadRemindersAsync();
        _refreshTimer.Start();
    }

    // =========================
    // Public Methods
    // =========================

    public IReadOnlyDictionary<DateTime, IReadOnlyList<ReminderDetail>> GetRemindersByMonth(DateTime month) {
        var dict = new Dictionary<DateTime, IReadOnlyList<ReminderDetail>>();
        foreach (var group in _cache
            .Where(r => r.ActionDate.Month == month.Month)
            .GroupBy(r => r.ActionDate.Date)
            .OrderBy(g => g.Key)) {
            dict[group.Key] = group.ToList();
        }
        return dict;
    }

    public List<ReminderDetail> GetRemindsListForMonth(DateTime month) {
        return _cache
            .Where(r => r.ActionDate.Date.Month == month.Month)
            .ToList();
    }

    partial void OnFilteredByActiveChanged(bool value) => ApplyFilter();

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    public void RequestClient(int clientID) => _selectionService.RequestSelectedClient(clientID);

    public void DeferDate(int id, int days) {
        var reminder = FilteredList.FirstOrDefault(r => r.Id == id);
        if (reminder != null) {
            var update = new ReminderUpdate { ActionDate = reminder.ActionDate.AddDays(days) };
            _ = UpdateReminderAsync(id, update);
        }
    }

    public void ToggleCompleted(int id) {
        var reminder = FilteredList.FirstOrDefault(r => r.Id == id);
        if (reminder != null) {
            var update = new ReminderUpdate { Completed = !reminder.Completed };
            _ = UpdateReminderAsync(id, update);
        }
    }

    public ReminderDetail? GetReminderByID(int id) => _cache.FirstOrDefault(r => r.Id == id);

    public bool DateHasReminders(DateTime date) => _cache.Any(r => r.ActionDate.Date == date.Date);

    public void ApplyDateFilter(DateTime date) {
        Filter = RemindersFilter.Date;
        _selectedDate = date;
        ApplyFilter();
    }

    // =========================
    // App Lifecycle
    // =========================
    private void OnSuspension() {
        _ctSource.Cancel();
        _ctSource.Dispose();
        OnUI(StopTimer);
    }

    private void OnResumeAsync() {
        _ctSource = new CancellationTokenSource();
        _ = StartTimerAsync();
    }

    private void StopTimer() => _refreshTimer.Stop();

    private async Task StartTimerAsync() {
        try {
            if (delaying) return;
            delaying = true;
            await Task.Delay(5000);
            delaying = false;
            OnUI(() => _refreshTimer.Start());
        } catch (Exception ex) {
            Debug.WriteLine(ex);
        }
    }

    // =========================
    // CRUD Methods
    // =========================
    public async Task LoadRemindersAsync(bool force = false) {
        var reminders = await _dataCoordinator.GetRemindersAsync(_ctSource.Token, force);
        if (reminders == null) return;

        var snapshot = reminders.OrderBy(r => r.ActionDate).ToList().AsReadOnly();
        var hash = snapshot.GetHashCode();

        if (_dataHash == hash) return;
        _dataHash = hash;
        _cache = snapshot;

        _dispatcher.TryEnqueue(ApplyFilter);
    }

    public async Task ReloadReminderAsync(int id) {
        var reminder = await _service.GetReminderAsync(id);
        if (reminder == null) return;

        var updated = _cache
            .Select(r => r.Id == id ? reminder : r)
            .ToList();

        _cache = updated;

        // Check if reminders for client specific contains the note
        if (ClientSpecific.FirstOrDefault(r => r.Id == id) != null)
            _dispatcher.TryEnqueue(() => ClientSpecific = UpdateReminder(id, reminder, ClientSpecific));

        _dispatcher.TryEnqueue(ApplyFilter);
    }

    public async Task<Result> UpdateReminderAsync(int id, ReminderUpdate update) {
        var result = await _service.UpdateReminderAsync(id, update);

        if (result.IsSuccess) await ReloadReminderAsync(id);
        return result;
    }

    public async Task DeleteReminderAsync(int id) {
        await _service.DeleteReminderAsync(id);

        _cache = _cache
            .Where(r => r.Id != id)
            .ToList()
            .AsReadOnly();

        if (Filter == RemindersFilter.Client) {
            OnUI(() => ClientSpecific = RemoveReminder(id, ClientSpecific));
        }

        OnUI(ApplyFilter);
    }

    private static ObservableCollection<ReminderDetail> UpdateReminder(int id, ReminderDetail reminder, ObservableCollection<ReminderDetail> collection) {
        return new ObservableCollection<ReminderDetail>(collection.Select(r => r.Id == id ? reminder : r));
    }

    private static ObservableCollection<ReminderDetail> RemoveReminder(int id, ObservableCollection<ReminderDetail> collection) {
        return new ObservableCollection<ReminderDetail>(collection.Where(r => r.Id != id));
    }

    // =========================
    // Event Handlers
    // =========================
    private void OnClientChanged(ClientDetail? client) {
        var reminders = client?.Reminders?
            .OrderBy(r => r.ActionDate)
            .ToList();

        OnUI(() => {
            ClientSpecific.Clear();

            if (reminders != null) {
                foreach (var reminder in reminders)
                    ClientSpecific.Add(reminder);
            }

            if (Filter == RemindersFilter.Client)
                ApplyFilter();
        });
    }

    private void OnReminderCreated() {
        _ = LoadRemindersAsync(force: true);
    }

    // =========================
    // Utility / Filtering
    // =========================
    private void ApplyFilter() {
        IEnumerable<ReminderDetail> source = _filter switch {
            RemindersFilter.All => _cache,
            RemindersFilter.Upcoming => _cache.Where(r => r.ActionDate > DateTime.Now.AddDays(-1)),
            RemindersFilter.Client => ClientSpecific,
            RemindersFilter.Date => DateSpecifc(),
            _ => []
        };

        FilteredList.Clear();

        foreach (var reminder in source) {
            if (!FilteredByActive)
                FilteredList.Add(reminder);
            else
                if (!reminder.Completed) { FilteredList.Add(reminder); }
        }

        // Piss
        if (!string.IsNullOrWhiteSpace(SearchQuery)) {
            var query = SearchQuery.Trim();
            var list = FilteredList.Where(r =>
            (r.Text ?? "").Contains(query, StringComparison.CurrentCultureIgnoreCase)
            ).ToList();

            FilteredList = new ObservableCollection<ReminderDetail>(list);
        }

        UpdateEndText();
    }

    private IReadOnlyList<ReminderDetail> DateSpecifc() {
        return _cache
            .Where(r => r.ActionDate.Date == _selectedDate.Date)
            .ToList()
            .AsReadOnly();
    }

    private void OnUI(Action action) {
        if (_dispatcher.HasThreadAccess) action();
        else _dispatcher.TryEnqueue(() => action());
    }

    private void UpdateEndText() {
        EndText = FilteredList.Count == 0
            ? "There are no Reminders 静か"
            : "We have reached the end of the list 和";
    }
}