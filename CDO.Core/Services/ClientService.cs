using CDO.Core.Constants;
using CDO.Core.DTOs.Clients;
using CDO.Core.DTOs.Clients.Notes;
using CDO.Core.ErrorHandling;
using CDO.Core.Interfaces;

namespace CDO.Core.Services;

public class ClientService(INetworkService network) : IClientService {
    private readonly INetworkService _network = network;

    // -----------------------------
    // GET
    // -----------------------------
    public Task<List<ClientDetail>?> GetAllClientsAsync() {
        return _network.GetAsync<List<ClientDetail>>(Endpoints.Clients);
    }

    public Task<List<ClientStub>?> GetClientStubsAsync(string? query, bool active) {
        var endpoint = Endpoints.Clients + $"?";
        if (active == true) { endpoint += $"active={active}&"; }
        if (!query.IsWhiteSpace()) { endpoint += $"query={query}"; }
        return _network.GetAsync<List<ClientStub>>(endpoint);
    }

    public Task<ClientDetail?> GetClientAsync(int id, CancellationToken ct = default) {
        return _network.GetAsync<ClientDetail>(Endpoints.Client(id), ct);
    }

    // -----------------------------
    // POST
    // -----------------------------
    public async Task<Result<ClientDetail>> CreateClientAsync(NewClient dto) {
        var result = await _network.PostAsync<NewClient, ClientDetail>(Endpoints.Clients, dto);
        if (!result.IsSuccess) return Result<ClientDetail>.Fail(TranslateError(result.Error!));
        return Result<ClientDetail>.Success(result.Value!);
    }

    public async Task<Result<ClientNote>> CreateClientNoteAsync(NewNote dto, int id) {
        var result = await _network.PostAsync<NewNote, ClientNote>(Endpoints.Note(id), dto);
        if (!result.IsSuccess) return Result<ClientNote>.Fail(TranslateError(result.Error!));
        return Result<ClientNote>.Success(result.Value!);
    }

    public Task<Result> MarkClientActiveAsync(int id) {
        return _network.PostAsync(Endpoints.ClientMarkActive(id));
    }

    public Task<Result> MarkClientInactiveAsync(int id) {
        return _network.PostAsync(Endpoints.ClientMarkInactive(id));
    }

    public Task<Result> MarkClientTTWAsync(int id) {
        return _network.PostAsync(Endpoints.ClientMarkTTW(id));
    }

    public Task<Result> UnMarkClientTTWAsync(int id) {
        return _network.PostAsync(Endpoints.ClientUnmarkTTW(id));
    }

    // -----------------------------
    // PATCH
    // -----------------------------
    public async Task<Result> UpdateClientAsync(int id, ClientUpdate dto) {
        var result = await _network.UpdateAsync(Endpoints.Client(id), dto);
        if (!result.IsSuccess) return Result.Fail(TranslateError(result.Error!));
        return Result.Success();
    }

    public async Task<Result> UpdateClientNote(NoteUpdate dto, int clientId, int noteId) {
        var result = await _network.UpdateAsync(Endpoints.Note(clientId, noteId), dto);
        if (!result.IsSuccess) return Result.Fail(TranslateError(result.Error!));
        return Result.Success();
    }

    // -----------------------------
    // DELETE Methods
    // -----------------------------
    public Task<Result> DeleteClientAsync(int id) {
        return _network.DeleteAsync(Endpoints.Client(id));
    }

    public Task<Result> DeleteClientNoteAsync(int clientId, int noteId) {
        return _network.DeleteAsync(Endpoints.Note(clientId, noteId));
    }

    // -----------------------------
    // Utility Methods
    // -----------------------------
    private static AppError TranslateError(AppError error) =>
        error.Kind switch {
            ErrorKind.Conflict => error with { Message = "A client with this ID already exists." },
            ErrorKind.Validation => error with { Message = "Invalid data." },
            _ => error
        };
}
