using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using EquipmentBorrowing.Api.Contracts;
using EquipmentBorrowing.Application.Services;
using EquipmentBorrowing.Domain;

namespace EquipmentBorrowing.Desktop.Services;

public sealed class EquipmentBorrowingApiClient(HttpClient http)
{
    public async Task<IReadOnlyList<StudentRow>> StudentsAsync() =>
        (await Send<StudentDto[]>(HttpMethod.Get, "students")).Select(s =>
            new StudentRow(s.Id, 0, s.StudentNumber, s.FullName, s.Contact, s.IsEligible)).ToArray();

    public async Task<IReadOnlyList<ItemRow>> EquipmentAsync(bool availableOnly = false) =>
        (await Send<EquipmentDto[]>(HttpMethod.Get, availableOnly ? "equipment?available=true" : "equipment")).Select(s =>
            new ItemRow(s.Id, 0, s.EquipmentCode, s.Name, s.Description, s.IsAvailable)).ToArray();

    public async Task<IReadOnlyList<LoanRow>> LoansAsync(LoanCriteria criteria)
    {
        var search = Uri.EscapeDataString(criteria.Text ?? "");
        var sort = criteria.Sort == LoanSort.Checkout ? "borrowedDate" : "expectedReturnDate";
        var direction = criteria.Descending ? "desc" : "asc";
        var route = criteria.StudentId is int student ? $"students/{student}/borrowings"
            : criteria.EquipmentId is int item ? $"equipment/{item}/borrowings"
            : $"borrowings?search={search}&status={criteria.Status}&sort={sort}&direction={direction}";
        return (await Send<BorrowingDto[]>(HttpMethod.Get, route)).Select(b =>
            new LoanRow(b.Id, b.StudentName ?? "", b.StudentNumber ?? "", b.EquipmentName ?? "",
                b.EquipmentCode ?? "", b.BorrowedDate, b.ExpectedReturnDate,
                Enum.Parse<BorrowingStatus>(b.Status), b.ReturnedDate, b.StudentId, b.EquipmentId)).ToArray();
    }

    public async Task<string> SaveStudentAsync(StudentRow? selected, string? number, string? name,
        string? contact, bool? allowed = null)
    {
        var body = new StudentInput(number, name, contact);
        var saved = selected is null
            ? await Send<StudentDto>(HttpMethod.Post, "students", body)
            : await Send<StudentDto>(HttpMethod.Put, $"students/{selected.Id}", body);
        if (selected is not null && allowed is bool eligibility && saved.IsEligible != eligibility)
        {
            try
            {
                await SetEligibilityAsync(selected, eligibility);
            }
            catch (Lab4Problem error)
            {
                throw new Lab4Problem($"Student details were saved. Eligibility update: {error.Message}",
                    refresh: true, unknown: error.Unknown, kind: error.Kind);
            }
        }
        return $"Saved student {saved.StudentNumber}.";
    }

    public async Task<string> SetEligibilityAsync(StudentRow? selected, bool allowed)
    {
        if (selected is null)
            throw new Lab4Problem("Select a student first.");
        var saved = await Send<StudentDto>(HttpMethod.Patch, $"students/{selected.Id}/eligibility",
            new EligibilityInput(allowed));
        return saved.IsEligible ? "Student is eligible." : "Student is restricted.";
    }

    public async Task<string> SaveEquipmentAsync(ItemRow? selected, string? code, string? name, string? description)
    {
        var body = new EquipmentInput(code, name, description);
        var saved = selected is null
            ? await Send<EquipmentDto>(HttpMethod.Post, "equipment", body)
            : await Send<EquipmentDto>(HttpMethod.Put, $"equipment/{selected.Id}", body);
        return $"Saved equipment {saved.EquipmentCode}.";
    }

    public async Task<string> IssueAsync(int? studentId, IReadOnlyList<int> ids, DateOnly? due, bool multiple)
    {
        if (multiple)
        {
            var result = await Send<CheckoutDto>(HttpMethod.Post, "checkout-requests",
                new CheckoutInput(studentId, ids.ToArray(), due));
            return $"Issued {result.Borrowings.Length} item(s).";
        }
        await Send<BorrowingDto>(HttpMethod.Post, "borrowings", new IssueInput(studentId, ids.SingleOrDefault() is var id && id != 0 ? id : null, due));
        return "Issued 1 item.";
    }

    public async Task<string> ReturnAsync(Guid? id)
    {
        if (id is null)
            throw new Lab4Problem("Select an active borrowing to return.");
        await Send<BorrowingDto>(HttpMethod.Post, $"borrowings/{id}/return", new ReturnInput());
        return "Equipment returned.";
    }

    private async Task<T> Send<T>(HttpMethod method, string route, object? body = null)
    {
        try
        {
            using var request = new HttpRequestMessage(method, route);
            if (body is not null)
                request.Content = JsonContent.Create(body);
            using var response = await http.SendAsync(request);
            if (response.IsSuccessStatusCode)
                return await response.Content.ReadFromJsonAsync<T>()
                    ?? throw new Lab4Problem("API returned an empty response.", unknown: method != HttpMethod.Get);
            ApiError? error = null;
            try { error = await response.Content.ReadFromJsonAsync<ApiError>(); }
            catch (Exception ex) when (ex is JsonException or NotSupportedException) { }

            var status = (int)response.StatusCode;
            var message = error?.Message ?? $"API returned HTTP {status}.";
            if (status >= 500)
                message = $"Server error (HTTP {status}). {message}";
            throw new Lab4Problem(message,
                refresh: response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Conflict,
                unknown: error?.Code == "commit_outcome_unknown");
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            if (method != HttpMethod.Get)
                throw new Lab4Problem("No HTTP response. The outcome is unknown. Reconnect and refresh to check whether the change was saved.", unknown: true);
            throw new Lab4Problem("No HTTP response from the API. Check the connection and refresh before retrying.");
        }
        catch (JsonException)
        {
            throw new Lab4Problem("The API response contained invalid JSON.", unknown: method != HttpMethod.Get);
        }
    }
}
