using CDO.Core.DTOs.Activities;
using CDO.Core.DTOs.Admin;
using CDO.Core.DTOs.Clients;
using CDO.Core.DTOs.Clients.Notes;
using CDO.Core.DTOs.Counselors;
using CDO.Core.DTOs.Employers;
using CDO.Core.DTOs.Placements;
using CDO.Core.DTOs.Reminders;
using CDO.Core.DTOs.SAs;
using CDO.Core.DTOs.Users;
using CDO.Core.Models;
using System.Text.Json.Serialization;

namespace CDO.Core.Serialization;

[JsonSerializable(typeof(ClientDetail))]
[JsonSerializable(typeof(List<ClientDetail>))]
[JsonSerializable(typeof(NewClient))]
[JsonSerializable(typeof(ClientUpdate))]

[JsonSerializable(typeof(ClientSummary))]
[JsonSerializable(typeof(List<ClientSummary>))]
[JsonSerializable(typeof(List<ClientStub>))]

[JsonSerializable(typeof(ClientNote))]
[JsonSerializable(typeof(List<ClientNote>))]
[JsonSerializable(typeof(NewNote))]
[JsonSerializable(typeof(NoteUpdate))]
[JsonSerializable(typeof(FormattedNote))]

[JsonSerializable(typeof(Counselor))]
[JsonSerializable(typeof(CounselorDetail))]
[JsonSerializable(typeof(List<Counselor>))]
[JsonSerializable(typeof(NewCounselor))]
[JsonSerializable(typeof(CounselorUpdate))]

[JsonSerializable(typeof(CounselorSummary))]
[JsonSerializable(typeof(List<CounselorSummary>))]
[JsonSerializable(typeof(List<CounselorStub>))]
[JsonSerializable(typeof(List<CounselorLookup>))]

[JsonSerializable(typeof(Employer))]
[JsonSerializable(typeof(List<Employer>))]
[JsonSerializable(typeof(EmployerDTO))]
[JsonSerializable(typeof(PlacementEmployer))]

[JsonSerializable(typeof(EmployerSummary))]
[JsonSerializable(typeof(List<EmployerSummary>))]

[JsonSerializable(typeof(PlacementDetail))]
[JsonSerializable(typeof(List<PlacementDetail>))]
[JsonSerializable(typeof(NewPlacement))]
[JsonSerializable(typeof(PlacementUpdate))]

[JsonSerializable(typeof(PlacementSummary))]
[JsonSerializable(typeof(List<PlacementSummary>))]

[JsonSerializable(typeof(ReminderDetail))]
[JsonSerializable(typeof(List<ReminderDetail>))]
[JsonSerializable(typeof(NewReminder))]
[JsonSerializable(typeof(ReminderUpdate))]

[JsonSerializable(typeof(SADetail))]
[JsonSerializable(typeof(SASummary))]
[JsonSerializable(typeof(List<SASummary>))]
[JsonSerializable(typeof(NewSA))]
[JsonSerializable(typeof(SAUpdate))]

[JsonSerializable(typeof(State))]
[JsonSerializable(typeof(List<State>))]

[JsonSerializable(typeof(AdminClientDetail))]
[JsonSerializable(typeof(List<AdminClientDetail>))]
[JsonSerializable(typeof(AdminClientSummary))]
[JsonSerializable(typeof(List<AdminClientSummary>))]
[JsonSerializable(typeof(ClientHistory))]
[JsonSerializable(typeof(List<ClientHistory>))]

[JsonSerializable(typeof(AdminClientNote))]
[JsonSerializable(typeof(List<AdminClientNote>))]

[JsonSerializable(typeof(NoteLog))]
[JsonSerializable(typeof(List<NoteLog>))]

[JsonSerializable(typeof(AdminSASummary))]
[JsonSerializable(typeof(List<AdminSASummary>))]
[JsonSerializable(typeof(UserSummary))]
[JsonSerializable(typeof(List<UserSummary>))]
[JsonSerializable(typeof(NewUser))]
[JsonSerializable(typeof(UserUpdate))]

[JsonSerializable(typeof(AdminReminderDetail))]
[JsonSerializable(typeof(List<AdminReminderDetail>))]
[JsonSerializable(typeof(ReminderLog))]
[JsonSerializable(typeof(List<ReminderLog>))]

[JsonSerializable(typeof(SessionToken))]
[JsonSerializable(typeof(UserStub))]

[JsonSerializable(typeof(UserHistory))]
[JsonSerializable(typeof(UserActivity))]
[JsonSerializable(typeof(List<UserActivity>))]

[JsonSerializable(typeof(DailySnapshot))]
public partial class SourceGenerationContext : JsonSerializerContext { }
