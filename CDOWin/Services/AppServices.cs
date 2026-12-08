using CDO.Abstractions.Navigation;
using CDO.Core.DTOs.Clients;
using CDO.Core.Interfaces;
using CDO.Core.Models;
using CDO.Core.Services;
using CDOWin.Data;
using CDOWin.Navigation;
using CDOWin.Observers;
using CDOWin.ViewModels;
using CDOWin.Views;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;

namespace CDOWin.Services;

public static class AppServices {
    // Network
    public static INetworkService NetworkService { get; private set; } = null!;

    // Lifecycle
    private static AppSuspensionService _suspensionService = new();
    private static readonly PowerStateObserver _powerObserver = new(_suspensionService);

    // Navigation
    public static INavigationService<CDOFrame>? Navigation { get; private set; }

    // Services (Network-based)
    public static IClientService ClientService { get; private set; } = null!;
    public static ICounselorService CounselorService { get; private set; } = null!;
    public static IEmployerService EmployerService { get; private set; } = null!;
    public static IServiceAuthorizationService SAService { get; private set; } = null!;
    public static IStateService StateService { get; private set; } = null!;
    public static IReminderService ReminderService { get; private set; } = null!;
    public static IPlacementService PlacementService { get; private set; } = null!;

    // Data Coordination
    public static DataCoordinator DataCoordinator { get; private set; } = null!;
    private static readonly DataInvalidationService _invalidationService = new();
    private static readonly ClientSelectionService _clientSelectionService = new();
    private static readonly CounselorSelectionService _counselorSelectionService = new();
    private static readonly EmployerSelectionService _employerSelectionService = new();
    private static readonly PlacementSelectionService _placementSelectionService = new();

    // ViewModels
    public static CalendarViewModel CalendarViewModel { get; private set; } = null!;
    public static ClientsViewModel ClientsViewModel { get; private set; } = null!;
    public static CounselorsViewModel CounselorsViewModel { get; private set; } = null!;
    public static EmployersViewModel EmployersViewModel { get; private set; } = null!;
    public static ServiceAuthorizationsViewModel SAsViewModel { get; private set; } = null!;
    public static RemindersViewModel RemindersViewModel { get; private set; } = null!;
    public static StatesViewModel StatesViewModel { get; private set; } = null!;
    public static PlacementsViewModel PlacementsViewModel { get; private set; } = null!;

    public static async Task InitializeServices(string baseAddress, string apiKey) {

        // Initialize network service
        var network = new NetworkService();
        await network.Initialize(baseAddress, apiKey);
        NetworkService = network;

        // Initialize child services
        ClientService = new ClientService(NetworkService);
        CounselorService = new CounselorService(NetworkService);
        EmployerService = new EmployerService(NetworkService);
        SAService = new ServiceAuthorizationService(NetworkService);
        ReminderService = new ReminderService(NetworkService);
        StateService = new StateService(NetworkService);
        PlacementService = new PlacementService(NetworkService);

        // Inject Services into DataCoordinator
        DataCoordinator = new DataCoordinator(
            ClientService,
            CounselorService,
            EmployerService,
            PlacementService,
            ReminderService,
            SAService,
            StateService,
            _invalidationService
        );

        // Initialize NavigationService
        var navigation = new NavigationService();
        navigation.AddNavigationHandlers(
            _clientSelectionService,
            _counselorSelectionService,
            _employerSelectionService,
            _placementSelectionService
            );
        Navigation = navigation;

        // Initialize ViewModels
        ClientsViewModel = new ClientsViewModel(
            ClientService,
            DataCoordinator,
            _clientSelectionService,
            _counselorSelectionService,
            _placementSelectionService,
            _invalidationService
        );

        CounselorsViewModel = new CounselorsViewModel(
            DataCoordinator,
            CounselorService,
            _counselorSelectionService,
            _clientSelectionService
            );

        EmployersViewModel = new EmployersViewModel(
            DataCoordinator,
            EmployerService,
            _employerSelectionService
            );

        SAsViewModel = new ServiceAuthorizationsViewModel(
            DataCoordinator,
            SAService,
            _clientSelectionService,
            _counselorSelectionService
            );

        RemindersViewModel = new RemindersViewModel(
            DataCoordinator,
            ReminderService,
            _clientSelectionService,
            _suspensionService
            );

        StatesViewModel = new StatesViewModel(DataCoordinator);

        PlacementsViewModel = new PlacementsViewModel(
            DataCoordinator,
            PlacementService,
            _clientSelectionService,
            _counselorSelectionService,
            _employerSelectionService,
            _placementSelectionService
            );

        CalendarViewModel = new CalendarViewModel(RemindersViewModel);

    }

    public static async Task<bool> LoadDataAsync() {
        var sw = Stopwatch.StartNew();

        var tasks = new List<Task> {
            DataCoordinator.GetClientsAsync(null, true),
            DataCoordinator.GetCounselorsAsync(null),
            DataCoordinator.GetEmployerSummariesAsync(),
            DataCoordinator.GetRemindersAsync(),
        };

        await Task.WhenAll(tasks);

        _ = LoadSecondaryDataAsync();
        sw.Stop();
        Debug.WriteLine($"LoadDataAsync completed in {sw.ElapsedMilliseconds}");
        return true;
    }

    public static async Task LoadSecondaryDataAsync() {
        _ = DataCoordinator.GetSAsAsync(null, true);
        _ = DataCoordinator.GetPlacementSummariesAsync(null, true);
        _ = StatesViewModel.LoadStatesAsync();
    }

    public static CreateCounselorViewModel CreateCounselorViewModel() {
        return new CreateCounselorViewModel(CounselorService);
    }

    public static CreateClientViewModel CreateClientViewModel() {
        return new CreateClientViewModel(CounselorService, ClientService);
    }

    public static CreateNoteViewModel CreateNoteViewModel(int id) {
        return new CreateNoteViewModel(ClientService, id);
    }

    public static CreateEmployerViewModel CreateEmployerViewModel() {
        return new CreateEmployerViewModel(EmployerService);
    }

    public static CreatePlacementViewModel CreatePlacementViewModel(ClientDetail client) {
        return new CreatePlacementViewModel(PlacementService, _invalidationService, client);
    }

    public static CreateReminderViewModel CreateReminderViewModel(int clientId) {
        return new CreateReminderViewModel(ReminderService, clientId);
    }

    public static CreateServiceAuthorizationsViewModel CreateServiceAuthorizationsViewModel(ClientDetail client) {
        return new CreateServiceAuthorizationsViewModel(SAService, _invalidationService, client);
    }

    public static List<State> States() => StatesViewModel.GetStates();
}
