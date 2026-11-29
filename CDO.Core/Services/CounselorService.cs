using CDO.Core.Constants;
using CDO.Core.DTOs.Counselors;
using CDO.Core.ErrorHandling;
using CDO.Core.Interfaces;
using CDO.Core.Models;

namespace CDO.Core.Services;

public class CounselorService(INetworkService network) : ICounselorService {
    private readonly INetworkService _network = network;

    // -----------------------------
    // GET
    // -----------------------------
    public Task<List<CounselorStub>?> GetCounselorStubsAsync(string? query) {
        var endpoint = Endpoints.Counselors;
        if (!query.IsWhiteSpace()) { endpoint += $"?query={query}"; }
        return _network.GetAsync<List<CounselorStub>>(endpoint);
    }

    public Task<List<CounselorLookup>?> GetCounselorLookupAsync() {
        return _network.GetAsync<List<CounselorLookup>>(Endpoints.CounselorLookups);
    }

    public Task<CounselorDetail?> GetCounselorAsync(int id) {
        return _network.GetAsync<CounselorDetail>(Endpoints.Counselor(id));
    }

    // -----------------------------
    // POST Methods
    // -----------------------------
    public async Task<Result<Counselor>> CreateCounselorAsync(NewCounselor dto) {
        var result = await _network.PostAsync<NewCounselor, Counselor>(Endpoints.Counselors, dto);
        if (!result.IsSuccess) return Result<Counselor>.Fail(TranslateError(result.Error!));
        return Result<Counselor>.Success(result.Value!);
    }

    // -----------------------------
    // PATCH Methods
    // -----------------------------
    public async Task<Result> UpdateCounselorAsync(int id, CounselorUpdate dto) {
        var result = await _network.UpdateAsync(Endpoints.Counselor(id), dto);
        if (!result.IsSuccess) return Result.Fail(TranslateError(result.Error!));
        return Result.Success();
    }

    // -----------------------------
    // DELETE Methods
    // -----------------------------
    public Task<Result> DeleteCounselorAsync(int id) {
        return _network.DeleteAsync(Endpoints.Counselor(id));
    }

    // -----------------------------
    // Utility Methods
    // -----------------------------
    private static AppError TranslateError(AppError error) =>
        error.Kind switch {
            ErrorKind.Conflict => error with { Message = "A Counselor with this ID already exists." },
            ErrorKind.Validation => error with { Message = "Invalid data." },
            _ => error
        };
}
