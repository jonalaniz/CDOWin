namespace CDO.Core.DTOs.Counselors;

public record CounselorLookup(
    int Id,
    string Name,
    int? CaseLoadID,
    string? Email,
    string? Phone
    ) {
    public override string ToString() {
        return CaseLoadID == null ? Name : $"{Name}, Case Load: {CaseLoadID}";
    }
}
